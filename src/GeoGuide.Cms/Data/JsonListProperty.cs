using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoGuide.Cms.Data;

/// <summary>Stores a short list that is always read together with its row, such as sources, as JSON in one column.</summary>
public static class JsonListProperty
{
    // Keeps Vietnamese readable in the database.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static void IsJsonList<T>(this PropertyBuilder<List<T>> property) => property
        .HasColumnType("jsonb")
        .HasDefaultValueSql("'[]'::jsonb")
        .HasSentinel(null)
        .HasConversion(
            list => JsonSerializer.Serialize(list, Options),
            json => JsonSerializer.Deserialize<List<T>>(json, Options) ?? new List<T>(),
            new ValueComparer<List<T>>(
                (left, right) => JsonSerializer.Serialize(left, Options) == JsonSerializer.Serialize(right, Options),
                list => JsonSerializer.Serialize(list, Options).GetHashCode(),
                list => list.ToList()));
}
