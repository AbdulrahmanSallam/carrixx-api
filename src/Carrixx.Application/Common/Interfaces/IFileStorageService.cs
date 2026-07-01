namespace Carrixx.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder = "");
    Task<bool> DeleteFileAsync(string fileUrl);
    Task<Stream> GetFileAsync(string fileUrl);
}