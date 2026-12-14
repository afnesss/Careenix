using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;

namespace Careenix.Business.Services.Implementations;

internal static class JsonSchemaBuilder
{
    private static readonly JsonSerializerOptions SerializerOptions = JsonSerializerOptions.Web;

    public static JsonNode Build(Type type, bool removeId = false)
    {
        return JsonSchemaExporter.GetJsonSchemaAsNode(SerializerOptions, type, new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = (context, node) => TransformNode(context, node, removeId)
        });
    }

    private static JsonNode TransformNode(
        JsonSchemaExporterContext context,
        JsonNode node,
        bool removeId)
    {
        if (node is JsonObject refObj && refObj.ContainsKey("$ref"))
        {
            return Build(context.TypeInfo.Type, removeId);
        }

        var allowed = context.PropertyInfo?.AttributeProvider?
            .GetCustomAttributes(typeof(AllowedValuesAttribute), false)
            .FirstOrDefault() as AllowedValuesAttribute;

        if (allowed is not null && node is JsonObject propertyNode)
        {
            propertyNode["enum"] = new JsonArray(
                allowed.Values.Select(value => value is null ? null : JsonValue.Create(value.ToString())).ToArray());
        }

        if (node is not JsonObject obj || obj["properties"] is not JsonObject properties)
        {
            return node;
        }

        if (removeId)
        {
            properties.Remove("id");
        }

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
