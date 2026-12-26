
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Careenix.Data.Constants;
using Careenix.Jobs.Html;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsReader(HtmlParser parser, CoolJobsDescriptionParser descriptionParser, ILogger<CoolJobsReader> logger)
{
    public (ICollection<CoolJobsOffer> Offers, string? NextCursor) ReadOffers(string html, string? nextData = null)
    {
        var document = parser.ParseDocument(html);

        ICollection<CoolJobsOffer> offers = [];

        foreach (var row in document.QuerySelectorAll("a.row"))
        {
            if (row is null)
            {
                continue;
            }

            var href = row.GetAttribute("href");
            var slug = href?.Split('/')[0];

            offers.Add(new CoolJobsOffer
            (
                row.GetAttribute("id")?.TrimStart('p') ?? string.Empty,
                row.QuerySelector(".col-pozice > div")?.TextContent.Trim() ?? string.Empty,
                VacancySources.CoolJobs.BaseUrl + href,
                slug,
                GetColumnValue(row, "col-mesicne"),
                GetColumnValue(row, "col-misto"),
                GetColumnValue(row, "col-homeoffice"),
                GetColumnValue(row, "col-zacatek"),
                GetColumnValue(row, "col-request_type")

            ));
        }
        var nextCursor = nextData ?? document.QuerySelector("#feed_loadnext")?.GetAttribute("data-nextdata");

        return (offers, nextCursor);
    }

    public (bool IsActive, ParsedDescription Description) ReadOfferDetails(string html)
    {
        var document = parser.ParseDocument(html);
        if (document.QuerySelector("div.archived-position-warning") is not null)
        {
            logger.LogWarning("{id} is archived, check it", document.QuerySelector("h1")?.FirstChild?.TextContent);
            return (false, new ParsedDescription([], string.Empty));
        }

        var additionalWarning = document.QuerySelector("span.top-request")?.TextContent.Trim();
        var bodyContent = document.QuerySelector("div.body");
        var description = descriptionParser.Parse(bodyContent, additionalWarning);
        return (true, description);
    }

    private static string GetColumnValue(IElement row, string columnClass)
    {
        var column = row.QuerySelector($".{columnClass}");
        column?.QuerySelector(".mobile-label")?.Remove();
        return column?.TextContent.Trim() ?? string.Empty;
    }
}