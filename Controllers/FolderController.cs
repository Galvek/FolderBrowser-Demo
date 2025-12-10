using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Caching.Memory;
using TestProject.Models.DTOs;
using TestProject.Repositories;
using TestProject.Services;

namespace TestProject.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class FolderController : ControllerBase
    {
        private readonly ILogger<FolderController> _logger;
        private readonly FolderService _folderService;

        public FolderController(ILogger<FolderController> logger, IMemoryCache cache) {
            _logger = logger;
            _folderService = new(new FolderRepository(), cache);
        }

        [HttpGet("directory")]
        public IActionResult Directory(string path)
        {
            _logger.LogInformation("GET request received at /Folder/Directories");

            try
            {
                DirectoryDTO directory = new(_folderService.GetDirectoryAsync(path).Result);

                return Ok(directory);
            }
            catch(Exception e)
            {
                _logger.LogError(e, "Error retrieving directory");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("download")]
        public IActionResult Download(string fullName)
        {
            _logger.LogInformation("GET request received at /Folder/Download");

            if (string.IsNullOrEmpty(fullName))
            {
                _logger.LogWarning("Download request with empty fullName");
                return BadRequest("Full name not provided.");
            }

            try
            {
                byte[] fileBytes = _folderService.DownloadFileAsync(fullName).Result;

                string fileName = Path.GetFileName(fullName);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out string? contentType))
                {
                    contentType = "application/octet-stream";
                }

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error downloading file");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("upload")]
        //[RequestSizeLimit(50_000_000)] we'll leave this off as it wasn't asked for
        public async Task<IActionResult> Upload(string path, IFormFile file)
        {
            _logger.LogInformation("POST request received at /Folder/Upload");

            if (file == null)
            {
                _logger.LogWarning("Upload request with no file");
                return BadRequest("No file uploaded.");
            }

            try
            {
                DirectoryDTO directory = new(await _folderService.UploadFileAsync(path, file));

                return Ok(directory);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error uploading file");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("search")]
        public IActionResult Search(string path, string keyword)
        {
            _logger.LogInformation("Get request received at /Folder/Search");

            try
            {
                DirectoryDTO result = new(path, _folderService.SearchDirectoryAsync(path, keyword).Result);

                return Ok(result);
            }
            catch(Exception e)      
            {
                _logger.LogError(e, "Error searching directory");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}