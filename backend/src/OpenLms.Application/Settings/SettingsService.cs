using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Application.Settings;

public record SettingsRequest(
    [Required, MaxLength(60)] string SiteName,
    [Required, RegularExpression("^#[0-9a-fA-F]{6}$")] string PrimaryColor,
    [Required, RegularExpression("^#[0-9a-fA-F]{6}$")] string BackgroundColor,
    [Required, RegularExpression("^#[0-9a-fA-F]{6}$")] string TextColor,
    [Required, AllowedValues("Inter", "Poppins", "Roboto", "Lora")] string FontFamily);

public class SettingsService(IAppDbContext db, IFileStorage files)
{
    public async Task<SiteSettings> GetAsync() =>
        await db.SiteSettings.FirstOrDefaultAsync() ?? new SiteSettings();

    public async Task UpdateAsync(SettingsRequest request)
    {
        var settings = await GetOrCreateAsync();
        settings.SiteName = request.SiteName.Trim();
        settings.PrimaryColor = request.PrimaryColor;
        settings.BackgroundColor = request.BackgroundColor;
        settings.TextColor = request.TextColor;
        settings.FontFamily = request.FontFamily;
        await db.SaveChangesAsync();
    }

    public async Task<bool> SetLogoAsync(byte[] data)
    {
        var extension = DetectImage(data);
        if (extension is null) return false;

        var settings = await GetOrCreateAsync();
        settings.LogoUrl = await files.SaveAsync(data, extension);
        await db.SaveChangesAsync();
        return true;
    }

    private async Task<SiteSettings> GetOrCreateAsync()
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is not null) return settings;

        settings = new SiteSettings { Id = SiteSettings.SingletonId };
        db.SiteSettings.Add(settings);
        return settings;
    }

    // Checks the file's first bytes instead of trusting its name
    private static string? DetectImage(ReadOnlySpan<byte> d)
    {
        if (d.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return ".png";
        if (d.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
        if (d.Length > 12 && d.StartsWith("RIFF"u8) && d[8..12].SequenceEqual("WEBP"u8))
            return ".webp";
        return null;
    }
}