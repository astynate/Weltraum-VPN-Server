using CSharpFunctionalExtensions;
using Microsoft.AspNetCore.Http;

namespace Weltraum.Services.External.FileService
{
    public interface IFileService
    {
        Task<Result<byte[]>> ReadFileAsync(string path);
        string ConvertSystemTypeToContentType(string? systemType);
        Task WriteFileAsync(string path, byte[] file);
        void DeleteFile(string path);
        Task SaveIFormFile(IFormFile file, string path);
        Task WriteFileAsync(string path, string? file);
    }
}