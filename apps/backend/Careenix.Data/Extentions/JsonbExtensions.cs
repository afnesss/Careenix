using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Extentions;

public static class JsonbExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new();

    public static PropertyBuilder<T> HasJsonbConversion<T>(this PropertyBuilder<T> property)
    {
        return property
            .HasColumnType("jsonb")
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonOptions),
                json => JsonSerializer.Deserialize<T>(json, JsonOptions)!,
                new ValueComparer<T>(
                    (left, right) => JsonSerializer.Serialize(left, JsonOptions)
                                  == JsonSerializer.Serialize(right, JsonOptions),
                    value => JsonSerializer.Serialize(value, JsonOptions).GetHashCode(),
                    value => JsonSerializer.Deserialize<T>(
                        JsonSerializer.Serialize(value, JsonOptions), JsonOptions)!));
    }
}
