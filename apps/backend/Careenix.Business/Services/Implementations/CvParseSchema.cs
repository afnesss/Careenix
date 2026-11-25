using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using Careenix.Data.ValueObjects;
using Microsoft.AspNetCore.StaticAssets;

namespace Careenix.Business.Services.Implementations;

public static class CvParseSchema
{
    public static readonly JsonSerializerOptions SerializerOptions = JsonSerializerOptions.Web;

    public static readonly JsonNode Schema = Build(typeof(CvParseResult));

    public static readonly JsonNode MainPart = BuildPart([
        "personal", "language", "headline", "summary", "sectionOrder", "sectionTitles",
        "education", "skills", "languages", "certificates", "awards", "publications", "interests"]);
    public static readonly JsonNode ExperiencePart = BuildPart(["experience"]);
    public static readonly JsonNode OtherPart = BuildPart(["volunteer", "projects", "customSections"]);

    private static JsonNode Build(Type type)
    {
        return JsonSchemaExporter.GetJsonSchemaAsNode(SerializerOptions, type, new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = TransformNode
        });
    }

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

    private static JsonNode TransformNode(JsonSchemaExporterContext context, JsonNode node)
    {
        if (node is JsonObject refObj && refObj.ContainsKey("$ref"))
        {
            return Build(context.TypeInfo.Type);
        }
        var allowed = context.PropertyInfo?.AttributeProvider?
            .GetCustomAttributes(typeof(AllowedValuesAttribute), false)//false - do not search this in parents (inherit)
            .FirstOrDefault() as AllowedValuesAttribute;

        if (allowed is not null && node is JsonObject propertyNode)
        {
            propertyNode["enum"] = new JsonArray(allowed.Values.Select(v => v is null ? null : JsonValue.Create(v.ToString())).ToArray());
        }

        if (node is not JsonObject obj || obj["properties"] is not JsonObject properties)
        {
            return node;
        }
        properties.Remove("id");

        obj["required"] = BuildRequired(properties);
        obj["additionalProperties"] = false;

        return obj;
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
