using FileHosting.Models.DTOs;
using FileHosting.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FileHosting.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly ILogger<FilesController> _logger;
    private readonly IValidator<UploadRequestDto> _validator;

    public FilesController(IFileService fileService, ILogger<FilesController> logger, IValidator<UploadRequestDto> validator)
    {
        _fileService = fileService;
        _logger = logger;
        _validator = validator;
    }

    [HttpPost("upload")]
    [DisableRequestSizeLimit]
    public async Task<IActionResult> Upload([FromForm] UploadRequestDto req)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(req);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

            var result = await _fileService.UploadFileAsync(req);
            return Ok(result);

            //if (req.File == null || req.File.Length == 0)
            //    return BadRequest("No file uploaded!");

            //if (req.File.Length > 100 * 1024 * 1024)
            //    return BadRequest("File size exeeds limit (100 MB)");

            //var result = await _fileService.UploadFileAsync(req);
            //return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("download/{slug}")]
    public async Task<IActionResult> Download(string slug)
    {
        try
        {
            var (fileStream, fileInfo, contentType) = await _fileService.DownloadFileAsync(slug);
            return File(fileStream, contentType, fileInfo.OriginalFileName);
        }

        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading file");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("info/{slug}")]
    public async Task<IActionResult> GetInfo(string slug)
    {
        var fileInfo = await _fileService.GetFileInfoAsync(slug);

        if (fileInfo == null)
            return NotFound("File not found");

        return Ok(fileInfo);
    }

    [HttpDelete("{slug}")]
    public async Task<IActionResult> Delete(string slug)
    {
        try
        {
            var result = await _fileService.DeleteFileAsync(slug);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
