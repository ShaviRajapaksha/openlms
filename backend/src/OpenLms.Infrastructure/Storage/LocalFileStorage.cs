using Microsoft.Extensions.Configuration;
using OpenLms.Application.Interfaces;

namespace OpenLms.Infrastructure.Storage;

public class LocalFileStorage(IConfiguration config) : IFileStorage
{
    public async Task<string> SaveAsync(byte[] data, string extension)
    {
        var name = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(Path.Combine(config["Storage:Path"]!, name), data);
        return $"/uploads/{name}";
    }
}