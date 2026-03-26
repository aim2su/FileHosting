using FileHosting.Models.DTOs;
using FluentValidation;

namespace FileHosting.Validators;

public class UploadRequestDtoValidator : AbstractValidator<UploadRequestDto>
{
    private readonly string[] _allowedImageTypes = { "image/jpeg", "image/png", "image/gif", "image/webp" };
    private readonly string[] _allowedVideoTypes = { "video/mp4", "video/mpeg", "video/quicktime" };
    private readonly string[] _allowedAudioTypes = { "audio/mpeg", "audio/wav", "audio/ogg" };
    private readonly string[] _allowedArchiveTypes = { "application/zip", "application/x-zip-compressed", "application/x-7z-compressed" };

    public UploadRequestDtoValidator() 
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required!")
            .Must(file => file != null && file.Length > 0).WithMessage("File is empty!");

        RuleFor(x => x.File)
            .Must(file => file != null && file.Length < (100 * 1024 * 1024))
            .WithMessage("Not more than 100 MB");

        RuleFor(x => x.File)
            .Must(file => file != null && IsAllowedExtension(file.FileName))
            .WithMessage("File extension is not allowed!");

        RuleFor(x => x.File)
            .Must(file => file != null && IsAllowedMimeType(file.ContentType))
            .WithMessage("File type is not allowed!");

        RuleFor(x => x.Message)
            .MaximumLength(1000).WithMessage("Message's maximum length is 1000 symbols!")
            .Matches("^[a-zA-Z0-9а-яА-Я\\s\\p{P}]*$")
            .WithMessage("Message contains invalid characters!");
    }

    private bool IsAllowedExtension(string name)
    {
        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp",
             ".mp4", ".avi", ".mov", ".mkv",
            ".mp3", ".wav", ".flac", ".aac",
            ".zip", ".7z", ".rar", ".tar", ".gz"
        };

        var extension = Path.GetExtension(name).ToLower();
        return allowedExtensions.Contains(extension);
    }

    private bool IsAllowedMimeType(string mimeType)
    { 
        var allowedMimes = _allowedImageTypes
            .Concat(_allowedVideoTypes)
            .Concat(_allowedAudioTypes)
            .Concat(_allowedArchiveTypes)
            .ToArray();

        return allowedMimes.Contains(mimeType);
    }

    private bool IsPotentialVirus(IFormFile file)
    {
        throw new NotImplementedException();
    }
}
