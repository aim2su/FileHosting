using FileHosting.Models.DTOs;
using FileHosting.Models.Entities;

namespace FileHosting.Services.Interfaces;

public interface IFileService
{
    Task<FileResponseDto> UploadFileAsync(UploadRequestDto req);
    Task<(Stream FileStream, FileEntity FileInfo, string ContentType)> DownloadFileAsync(string slug);
    Task<bool> DeleteFileAsync(string slug);
    Task<FileResponseDto?> GetFileInfoAsync(string slug);
}
