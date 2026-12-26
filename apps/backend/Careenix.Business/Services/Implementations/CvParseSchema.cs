using System.Text.Json;
using System.Text.Json.Nodes;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Implementations;

public static class CvParseSchema
{
    public static readonly JsonSerializerOptions SerializerOptions = JsonSerializerOptions.Web;

    public static readonly JsonNode Schema = Build(typeof(CvParseResult));

    public static readonly JsonNode MainPart = BuildPart([
        "personal", "language", "headline", "summary", "sectionTitles",
        "education", "skills", "languages", "certificates", "awards", "publications", "interests"]);
    public static readonly JsonNode ExperiencePart = BuildPart(["experience"]);
    public static readonly JsonNode OtherPart = BuildPart(["volunteer", "projects", "customSections", "sectionOrder"]);

    private static JsonNode Build(Type type) => JsonSchemaBuilder.Build(type, removeId: true);

    private static JsonNode BuildPart(string[] sections)
    {
        var schema = Schema.DeepClone();
        var root = schema["properties"]!.AsObject();

        foreach (var key in root.Select(p => p.Key).ToList())
        {
            if (key != "content" && !sections.Contains(key))
            {
                root.Remove(key);
            }
        }

        var content = root["content"]!.AsObject();
        var properties = content["properties"]!.AsObject();

        foreach (var key in properties.Select(p => p.Key).ToList())
        {
            if (!sections.Contains(key))
            {
                properties.Remove(key);
            }
        }
        schema["required"] = BuildRequired(root);
        content["required"] = BuildRequired(properties);

        return schema;
    }

    private static JsonArray BuildRequired(JsonObject properties)
    {
        var required = new JsonArray();
        foreach (var property in properties)
        {
            required.Add(property.Key);
        }
        return required;
    }
}
