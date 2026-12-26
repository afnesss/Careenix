using System.Text.Json.Serialization;

namespace Careenix.Data.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ImprovementKind>))]
public enum ImprovementKind
{
    [JsonStringEnumMemberName("learn")] Learn,
    [JsonStringEnumMemberName("add-to-cv")] AddToCv
}
