using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

/// <summary>What the admin fills in about a tour, including its stops.</summary>
public class TourFormViewModel
{
    public const int MinimumStops = 2;

    [Display(Name = "Tên tour")]
    [Required, StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Giới thiệu ngắn (không bắt buộc)")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Hiện trên app")]
    public bool IsActive { get; set; } = true;

    /// <summary>Ids of the places, in walking order.</summary>
    public List<Guid> StopIds { get; set; } = [];

    /// <summary>Every place that can be a stop. Only shown, never submitted.</summary>
    public IReadOnlyList<TourPlace> Places { get; set; } = [];
}

public sealed record TourPlace(Guid Id, string Name, double Latitude, double Longitude, bool IsActive);
