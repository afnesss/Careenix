using System.Text.Json.Serialization;

namespace Careenix.Data.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<RequirementStatus>))]
public enum RequirementStatus
{
    [JsonStringEnumMemberName("missing")] Missing = 0,
    [JsonStringEnumMemberName("weak")] Weak = 25,
    [JsonStringEnumMemberName("partial")] Partial = 50,
    [JsonStringEnumMemberName("mostly")] Mostly = 75,
    [JsonStringEnumMemberName("met")] Met = 100
}
