using FileHosting.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FileHosting.Models.Entities;

public class FileEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    public string UniqueSlug { get; set; }
    [Required]
    public string OriginalFileName { get; set; }
    [Required]
    public string StoredFileName { get; set; }
    public string? Message { get; set; }
    public string ContentType { get; set; }
    public long FileSize { get; set; }

    public string FileExtension { get; set; }
    public FileType Type { get; set; }
    public int DownloadCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsDeleted { get; set; }
}
