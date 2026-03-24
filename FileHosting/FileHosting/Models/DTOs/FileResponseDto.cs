using FileHosting.Models.Enums;

namespace FileHosting.Models.DTOs;

public class FileResponseDto
{
    public Guid Id { get; set; }
    public string DownloadUrl { get; set; }
    public string UniqueSlug { get; set; }
    public string OriginalFileName { get; set; }
    public string? Message { get; set; }
    public long? FileSize { get; set; }
    public string FileSizeFormatted { get; set; }
    public FileType Type {  get; set; }
    public DateTime CreatedAt { get; set; }
    public int DownloadCount { get; set; }
}
