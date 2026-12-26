using System.Threading.Channels;
using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Careenix.Data.ValueObjects;
using Careenix.Jobs.Common;
using Careenix.Jobs.Extensions;
using LanguageDetection;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsScraper(
    CoolJobsClient _client,
    CoolJobsReader _reader,
    CoolJobsMapper _mapper,
    CareenixDbContext _db,
    LanguageDetector languageDetector,
    ILogger<CoolJobsScraper> _logger) : IVacancyScraper
{
    public string SourceKey => VacancySources.CoolJobs.Key;

    public async Task<ScrapeResult> RunAsync(CancellationToken ct)
    {

        var runStartedAt = DateTime.UtcNow;

        var options = new BoundedChannelOptions(capacity: 100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = true
        };

        var channel = Channel.CreateBounded<CoolJobsOffer>(options);
        var producer = ProduceAsync(channel.Writer, ct);
        var consumer = ConsumeAsync(channel.Reader, ct);

        await producer;
        var result = await consumer;

        int deactivated = await _db.DeactivateUnseenAsync(SourceKey, runStartedAt, null, result.Seen, _logger, ct);
        _logger.LogInformation("CoolJobs: deactivated {Count} vacancies not seen in this run", deactivated);

        return result;

    }

    private async Task ProduceAsync(ChannelWriter<CoolJobsOffer> writer, CancellationToken ct)
    {
        try
        {
            var html = await _client.GetFirstPageAsync(ct);
            var (firstOffers, nextCursor) = _reader.ReadOffers(html);

            _logger.LogInformation("CoolJobs: first page fetched, {Count} offers found", firstOffers.Count);

            foreach (var offer in firstOffers)
            {
                await writer.WriteAsync(offer, ct);
            }

            int pageNumber = 1;

            while (nextCursor is not null)
            {
                pageNumber++;

                CoolJobsPage page = await _client.GetNextPageAsync(nextCursor, ct);
                var (offers, cursor) = _reader.ReadOffers(page.Html, page.NextData);

                _logger.LogInformation("CoolJobs: page {PageNumber} fetched, {Count} offers found", pageNumber, offers.Count);

                foreach (var offer in offers)
                {
                    await writer.WriteAsync(offer, ct);
                }
                nextCursor = cursor;
            }

            _logger.LogInformation("CoolJobs: producer finished, {PageCount} pages total", pageNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in producer in coolJobs");
            throw;
        }
        finally
        {
            writer.Complete();
        }
    }

    private async Task<ScrapeResult> ConsumeAsync(ChannelReader<CoolJobsOffer> reader, CancellationToken ct)
    {
        int seen = 0, added = 0, updated = 0, skipped = 0;
        await foreach (var offer in reader.ReadAllAsync(ct))
        {
            seen++;
            Vacancy incoming = _mapper.Map(offer);

            string detailHtml = await _client.GetPageAsync(offer.ExternalUrl, ct);
            var (IsActive, Description) = _reader.ReadOfferDetails(detailHtml);

            incoming.IsActive = IsActive;
            incoming.DetailFetchedAt = DateTime.UtcNow;

            List<DescriptionBlock> descriptionBlocks = Description.Blocks.ToList();

            if (!string.IsNullOrWhiteSpace(offer.StartDate))
            {
                descriptionBlocks.Add(new DescriptionBlock
                {
                    Type = "paragraph",
                    Text = $"Nástup (délka smlouvy): {offer.StartDate}"
                });
            }

            incoming.DescriptionBlocks = descriptionBlocks;
            incoming.DescriptionText = Description.PlainText;
            incoming.OriginalLanguage = languageDetector.DetectOrEmpty(Description.PlainText);

            bool? wasAdded = await _db.UpsertAsync(incoming, ct);
            if (wasAdded == true) added++;
            else if (wasAdded == false) updated++;
            else skipped++;

            if (seen % VacancySources.SaveBatchSize == 0)
            {
                await _db.SaveChangesAsync(ct);
                _logger.LogInformation("CoolJobs: saved. running totals seen={Seen} added={Added} updated={Updated}, skipped={Skipped}", seen, added, updated, skipped);
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("CoolJobs finished: seen={Seen} added={Added} updated={Updated}", seen, added, updated);

        return new ScrapeResult(seen, added, updated, skipped);

    }
}
