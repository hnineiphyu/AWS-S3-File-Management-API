
using Amazon.S3;
using Microsoft.AspNetCore.Mvc;
using S3.Demo.Test.Interfaces;

namespace S3.Demo.Test.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IFileUploadService _uploadService;
        private readonly IFileDownloadService _downloadService;
        private readonly IFileDeleteService _deleteService;

        public FilesController(
            IFileUploadService uploadService,
            IFileDownloadService downloadService,
            IFileDeleteService deleteService)
        {
            _uploadService = uploadService;
            _downloadService = downloadService;
            _deleteService = deleteService;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile(
            IFormFile file,
            [FromQuery] string bucketName)
        {
            string result = await _uploadService.UploadFileAsync(
                file, bucketName);

            return Ok(result);
        }


        [HttpGet("download")]
        public async Task<IActionResult> DownloadFile(
            [FromQuery] string bucketName,
            [FromQuery] string fileName)
        {
              var stream = await _downloadService.DownloadFileAsync(
                    bucketName, fileName);

                return File(
                    stream,
                    "application/octet-stream",
                    fileName);
            
            
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteFile(
            [FromQuery] string bucketName,
            [FromQuery] string fileName)
        {
            
                string result = await _deleteService.DeleteFileAsync(
                    bucketName, fileName);

                return Ok(result);
            
        }


    }
}
