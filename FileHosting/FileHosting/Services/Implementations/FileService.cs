using Azure.Core;
using FileHosting.Data;
using FileHosting.Models.DTOs;
using FileHosting.Models.Entities;
using FileHosting.Models.Enums;
using FileHosting.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text.Json;

namespace FileHosting.Services.Implementations;

public class FileService : IFileService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileService> _logger;
    private const string UploadFolder = "uploads";

    public FileService(AppDbContext context, IWebHostEnvironment environment, ILogger<FileService> logger) 
    {
        _context = context;
        _env = environment;
        _logger = logger;
    }





    public async Task<FileResponseDto> UploadFileAsync(UploadRequestDto req)
    {
        var slug = GenerateSlug();

        var fileType = GetFileType(req.File);


        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(req.File.FileName)}";
        var uploadPath = Path.Combine(_env.WebRootPath ?? "wwwroot", UploadFolder);

        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        var filePath = Path.Combine(uploadPath, storedFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await req.File.CopyToAsync(stream);
        }

        var fileEntity = new FileEntity
        {
            UniqueSlug = slug,
            OriginalFileName = req.File.FileName,
            StoredFileName = storedFileName,
            Message = req.Message,
            ContentType = req.File.ContentType,
            FileSize = req.File.Length,
            FileExtension = Path.GetExtension(req.File.FileName),
            Type = fileType,
            ExpiresAt = DateTime.UtcNow.AddDays(2)
        };

        await _context.Files.AddAsync(fileEntity);
        await _context.SaveChangesAsync();

        return MapToResponseDto(fileEntity);
    }

    public async Task<(Stream FileStream, FileEntity FileInfo, string ContentType)> DownloadFileAsync(string slug)
    {
        var entity = await _context.Files
            .FirstOrDefaultAsync(f => f.UniqueSlug == slug && !f.IsDeleted) ??
            throw new KeyNotFoundException("File is not available! It might have never exist or just be deleted!");

        entity.DownloadCount++;
        await _context.SaveChangesAsync();

        var filePath = Path.Combine(_env.WebRootPath ?? "wwwroot", 
            UploadFolder, 
            entity.StoredFileName);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Physical file not found!");

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return (stream, entity, entity.ContentType);
    }







    public async Task<bool> DeleteFileAsync(string slug)
    {
        var entity = await _context.Files
            .FirstOrDefaultAsync(f => f.UniqueSlug == slug && !f.IsDeleted)
            ?? throw new KeyNotFoundException("File not found!");

        var path = Path.Combine(_env.WebRootPath ?? "wwwroot", UploadFolder, entity.StoredFileName);

        if (File.Exists(path))
            File.Delete(path);

        entity.IsDeleted = true;

        await _context.SaveChangesAsync();

        return true;

    }


    public async Task<FileResponseDto?> GetFileInfoAsync(string slug)
    {
        var entity = await _context.Files
            .FirstOrDefaultAsync(f => f.UniqueSlug == slug && !f.IsDeleted) ??
            throw new KeyNotFoundException("File not found!");

        if (entity == null)
            return null;

        return MapToResponseDto(entity);
    }



    private FileType GetFileType(IFormFile file) 
    {
        var extension = Path.GetExtension(file.FileName).ToLower();

        var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"};
        var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv" };
        var audioExtensions = new[] { ".mp3", ".wav", ".flac", ".aac", ".ogg" };
        var archiveExtensions = new[] { ".zip", ".7z", ".rar", ".tar", ".gz" };

        if (imageExtensions.Contains(extension))
            return FileType.Image;
        if (videoExtensions.Contains(extension))
            return FileType.Video;
        if (audioExtensions.Contains(extension))
            return FileType.Audio;
        if (archiveExtensions.Contains(extension))
            return FileType.Archive;

        return FileType.Other;
    }

    private string GenerateSlug()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("/", "_")
            .Replace("+", "-")
            .TrimEnd('=')[..8];
    }

    private FileResponseDto MapToResponseDto(FileEntity entity)
    {
        return new FileResponseDto
        {
            Id = entity.Id,
            DownloadUrl = $"/api/files/download/{entity.UniqueSlug}",
            UniqueSlug = entity.UniqueSlug,
            OriginalFileName = entity.OriginalFileName,
            Message = entity.Message,
            FileSize = entity.FileSize,
            FileSizeFormatted = FormatFileSize(entity.FileSize),
            Type = entity.Type,
            CreatedAt = entity.CreatedAt,
            DownloadCount = entity.DownloadCount
        };
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
