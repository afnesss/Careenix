using System.ClientModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using Careenix.Business.Exceptions;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace Careenix.Business.Services.Ai;

#pragma warning disable OPENAI001
public sealed class AiJsonClient(ChatClient client, ILogger<AiJsonClient> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<T> CompleteJsonAsync<T>(
        string systemPrompt,
        string userPrompt,
        string schemaName,
        JsonNode schema,
        ChatReasoningEffortLevel effort,
        string errorCode,
        CancellationToken ct)
    {
        //config pro chatclient
        var options = new ChatCompletionOptions
        {
            ReasoningEffortLevel = effort,
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: schemaName,
                jsonSchema: BinaryData.FromString(schema.ToJsonString()),
                jsonSchemaIsStrict: true)
        };

        //message do ai
        ClientResult<ChatCompletion> completion;
        try
        {
            completion = await client.CompleteChatAsync(
                [new SystemChatMessage(systemPrompt), new UserChatMessage(userPrompt)],
                options,
                ct);
        }
        catch (ClientResultException ex)
        {
            logger.LogError(ex, "OpenAI {Schema} request failed", schemaName);
            throw new InternalServerErrorException(errorCode, ex);
        }

        //odrzeni odpovedi
        var content = completion.Value.Content.FirstOrDefault();
        if (completion.Value.FinishReason != ChatFinishReason.Stop
            || !string.IsNullOrEmpty(content?.Refusal)
            || string.IsNullOrWhiteSpace(content?.Text))
        {
            logger.LogError(
                "OpenAI {Schema} returned no usable content. FinishReason: {Reason}, Refusal: {Refusal}",
                schemaName,
                completion.Value.FinishReason,
                content?.Refusal);

            throw new InternalServerErrorException(errorCode);
        }

        try
        {
            return JsonSerializer.Deserialize<T>(content.Text, JsonOptions)
                ?? throw new JsonException($"{schemaName} response was null");
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "OpenAI {Schema} returned invalid JSON", schemaName);
            throw new InternalServerErrorException(errorCode);
        }
    }
}
#pragma warning restore OPENAI001
