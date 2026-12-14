using System.Text.Json.Serialization;

namespace Careenix.Data.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<RequirementImportance>))]
public enum RequirementImportance
{
    [JsonStringEnumMemberName("must")] Must,
    [JsonStringEnumMemberName("nice")] Nice
}
