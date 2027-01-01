namespace OpenLms.Application.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(byte[] data, string extension);
}