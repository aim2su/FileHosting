using System.ComponentModel.DataAnnotations;

namespace FileHosting.Models.DTOs;

public class UploadRequestDto
{
    [Required]
    public IFormFile File { get; set; }

    [MaxLength(1000)]
    public string? Message { get; set; }
}
