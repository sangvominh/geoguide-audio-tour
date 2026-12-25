namespace GeoGuide.Cms.Data;

public class CmsBootstrapOptions
{
    public const string SectionName = "CmsBootstrap";

    public BootstrapUserOptions Admin { get; set; } = new();
}

public class BootstrapUserOptions
{
    public string Email { get; set; } = "admin@geoguide.local";

    public string Password { get; set; } = string.Empty;

    public string DisplayName { get; set; } = "System Admin";
}
