using System.Text.Json.Serialization;

namespace Careenix.Data.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ImprovementImpact>))]
public enum ImprovementImpact
{
    [JsonStringEnumMemberName("high")] High,
    [JsonStringEnumMemberName("medium")] Medium,
    [JsonStringEnumMemberName("low")] Low
}
