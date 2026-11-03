using System.Runtime.CompilerServices;
using System.Text.Json;
using Careenix.Data.Constants;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Mpsv;

public class MpsvClient(HttpClient http, ILogger<MpsvClient> logger)
{
    private const int BatchSize = 200;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private record ParseResult(List<MpsvOffer[]> Batches, bool InsideArray, bool Done, int Consumed, JsonReaderState State);

    public async IAsyncEnumerable<MpsvOffer[]> GetFeedAsync([EnumeratorCancellation] CancellationToken ct)
    {
        var response = await http.GetAsync(VacancySources.Mpsv.JsonUrl, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct);

        var buffer = new byte[64 * 1024];
        var bufferLength = 0;
        var state = new JsonReaderState();
        var insideArray = false;
        var batch = new List<MpsvOffer>();
        var done = false;

        while (!done)
        {
            var bytesRead = await stream.ReadAsync(buffer.AsMemory(bufferLength, buffer.Length - bufferLength), ct);
            bufferLength += bytesRead;
            var isFinalBlock = bytesRead == 0;

            var result = ParseAvailable(buffer.AsSpan(0, bufferLength), isFinalBlock, state, insideArray, batch);

            foreach (var completedBatch in result.Batches)
            {
                yield return completedBatch;
            }

            insideArray = result.InsideArray;
            done = result.Done;
            state = result.State;

            var remaining = bufferLength - result.Consumed;
            buffer.AsSpan(result.Consumed, remaining).CopyTo(buffer);
            bufferLength = remaining;

            if (isFinalBlock && !done)
            {
                throw new InvalidOperationException("MPSV feed ended before the offers array was closed.");
            }

            if (bufferLength == buffer.Length)
            {
                Array.Resize(ref buffer, buffer.Length * 2);
            }
        }

        if (batch.Count > 0)
        {
            yield return batch.ToArray();
        }

        logger.LogInformation("MPSV: finished streaming");
    }

    private static ParseResult ParseAvailable(
        ReadOnlySpan<byte> data,
        bool isFinalBlock,
        JsonReaderState state,
        bool insideArray,
        List<MpsvOffer> batch)
    {
        var reader = new Utf8JsonReader(data, isFinalBlock, state);
        List<MpsvOffer[]> completedBatches = [];
        var done = false;

        while (true)
        {
            var checkpoint = reader;
            if (!reader.Read())
            {
                reader = checkpoint;
                break;
            }

            if (!insideArray)
            {
                if (reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("polozky"))
                {
                    if (!reader.Read()) { reader = checkpoint; break; }
                    insideArray = true;
                }
                continue;
            }

            if (reader.TokenType == JsonTokenType.EndArray)
            {
                done = true;
                break;
            }

            var probe = reader;
            if (!probe.TrySkip()) { reader = checkpoint; break; }

            batch.Add(JsonSerializer.Deserialize<MpsvOffer>(ref reader, JsonOptions)!);

            if (batch.Count == BatchSize)
            {
                completedBatches.Add(batch.ToArray());
                batch.Clear();
            }
        }

        return new ParseResult(completedBatches, insideArray, done, (int)reader.BytesConsumed, reader.CurrentState);
    }
}
