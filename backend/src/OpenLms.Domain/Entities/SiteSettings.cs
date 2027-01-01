using OpenLms.Domain.Common;

namespace OpenLms.Domain.Entities;

public class SiteSettings : BaseEntity
{
    // Fixed ID, so there is only ever one row
    public static readonly Guid SingletonId = new("00000000-0000-0000-0000-000000000001");

    public string SiteName { get; set; } = "OpenLMS";
    public string? LogoUrl { get; set; }
    public string PrimaryColor { get; set; } = "#2563eb";
    public string BackgroundColor { get; set; } = "#ffffff";
    public string TextColor { get; set; } = "#111827";
    public string FontFamily { get; set; } = "Inter";
}