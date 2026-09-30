using System.Text.Json.Nodes;
using Careenix.Data.Entities;
using OpenAI.Chat;

namespace Careenix.Jobs.Enrichment.Services.Implementations;

public class VacancyEnrichService(IEnumerable<IEnrichmentFieldModule> modules, ChatClient client) : IVacancyEnrichService
{
    private JsonObject BuildSchema(IEnumerable<IEnrichmentFieldModule> modules)
    {
        var required = new JsonArray();
        var properties = new JsonObject();

        foreach (var module in modules)
        {
            properties[module.Name] = module.SchemaFragment;
            required.Add(module.Name);
        }

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = required,
            ["additionalProperties"] = false,
        };
    }
    public async Task EnrichAsync(Vacancy vacancy, CancellationToken ct = default)
    {
        if (vacancy.EnrichedAt is not null) return;

        IEnumerable<IEnrichmentFieldModule> selectedModules = modules.Where(module => module.isApplicable(vacancy));
        var schemaJson = BinaryData.FromString(BuildSchema(selectedModules).ToString());

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat
            (
                jsonSchemaFormatName: "vacancy_enrichment",
                jsonSchema: schemaJson,
                jsonSchemaIsStrict: true
            )
        };
        var fields = string.Join('\n', selectedModules.Select((m, i) =>
        {
            var context = m.GetContext(vacancy);
            return context is null
                ? $"{i + 1}. {m.Name}: {m.PromptFragment}"
                : $"{i + 1}. {m.Name}: {m.PromptFragment} Additional context: {context}";
        }));

        var prompt = $"""
        Extract the following fields from the job vacancy below. Base your answers on the title and description, and on
        any additional context provided for a specific field below.

        {fields}

        Title: {vacancy.Title}
        Description: {vacancy.DescriptionText}
        """;

        var completion = await client.CompleteChatAsync(
        [new UserChatMessage(prompt)],
        options,
        cancellationToken: ct);

        var response = JsonNode.Parse(completion.Value.Content[0].Text)!.AsObject();

    }
}