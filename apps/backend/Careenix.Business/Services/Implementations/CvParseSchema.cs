using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using Careenix.Data.ValueObjects;

namespace Careenix.Business.Services.Implementations;

public static class CvParseSchema
{
    public static readonly JsonSerializerOptions SerializerOptions = JsonSerializerOptions.Web;

    public static readonly JsonNode Schema = Build(typeof(CvParseResult));

    private static JsonNode Build(Type type)
    {
        return JsonSchemaExporter.GetJsonSchemaAsNode(SerializerOptions, type, new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = TransformNode
        });
    }

    private static JsonNode TransformNode(JsonSchemaExporterContext context, JsonNode node)
    {
        if (node is JsonObject refObj && refObj.ContainsKey("$ref"))
        {
            return Build(context.TypeInfo.Type);
        }

        if (node is not JsonObject obj || obj["properties"] is not JsonObject properties)
        {
            return node;
        }

        var required = new JsonArray();
        foreach (var property in properties)
        {
            required.Add(property.Key);
        }

        obj["required"] = required;
        obj["additionalProperties"] = false;

        return obj;
    }
}
