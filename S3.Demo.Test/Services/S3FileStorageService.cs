using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Net;
using S3.Demo.Test.Interfaces;
using S3.Demo.Test.Logging;

namespace S3.Demo.Test.Services
{
    public class S3FileStorageService : IFileUploadService, IFileDownloadService, IFileDeleteService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly IExceptionService _exceptionService;
        private readonly IAppLogger _logger;
        private readonly IFileValidation _fileValidation;


        /*public S3FileStorageService(IAmazonS3 s3Client, ILogger<S3FileStorageService> logger)
        {
            _s3Client = s3Client;
            _logger = logger;
        }*/

        public S3FileStorageService(
            IAmazonS3 s3Client,
            IFileValidation fileValidation,
            IExceptionService exceptionService,
            IAppLogger logger)
        {
            _s3Client = s3Client;
            _fileValidation = fileValidation;
            _exceptionService = exceptionService;
            _logger = logger;
        }
        //uplodad file 
        /*public async Task<string> UploadFileAsync(IFormFile file, string bucketName)
        {

            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is required for upload.");
            }

            if (string.IsNullOrEmpty(bucketName))
            {
                throw new ArgumentException("Bucket name is required for upload.");
            }

            string extension = Path.GetExtension(file.FileName);

            if (!string.Equals(extension, ".jpg",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only JPG files are allowed.");
            }


            try
            {
                var request = new PutObjectRequest
                {
                    BucketName = bucketName,
                    Key = file.FileName,
                    InputStream = file.OpenReadStream(),
                    ContentType = file.ContentType
                };
                var response = await _s3Client.PutObjectAsync(request);
                if (response.HttpStatusCode == HttpStatusCode.OK)
                {
                    return $"File '{file.FileName}' uploaded successfully to bucket '{bucketName}'.";
                }
                else
                {
                    _logger.LogError($"Failed to upload file '{file.FileName}' to bucket '{bucketName}'. Status code: {response.HttpStatusCode}");
                    return $"Failed to upload file '{file.FileName}' to bucket '{bucketName}'.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while uploading file '{file.FileName}' to bucket '{bucketName}'.");
                throw;
            }
        }*/
        /*public async Task<string> UploadFileAsync(
                                                IFormFile file,
                                                string bucketName)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("Upload failed: File is empty.");
                throw new ArgumentException(
                    "File is required for upload.");
            }

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                _logger.LogWarning("Upload failed: Bucket name is empty.");
                throw new ArgumentException(
                    "Bucket name is required for upload.");
            }

            string extension = Path.GetExtension(file.FileName);

            if (!string.Equals(
                extension,
                ".jpg",
                StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    $"Invalid file type: {file.FileName}");

                throw new ArgumentException(
                    "Only JPG files are allowed.");
            }

            return await _exceptionService.ExecuteAsync(
                async () =>
                {
                    string fileName = Path.GetFileName(file.FileName);

                    _logger.LogInformation(
                        $"Starting upload: {fileName}");

                    using var stream = file.OpenReadStream();

                    var request = new PutObjectRequest
                    {
                        BucketName = bucketName,
                        Key = fileName,
                        InputStream = stream,
                        ContentType = "image/jpeg"
                    };

                    var response =
                        await _s3Client.PutObjectAsync(request);

                    if (response.HttpStatusCode != HttpStatusCode.OK)
                    {
                        throw new InvalidOperationException(
                            $"Upload failed with status {response.HttpStatusCode}.");
                    }

                    _logger.LogInformation(
                        $"Uploaded {fileName} successfully to {bucketName}");

                    return $"File '{fileName}' uploaded successfully to bucket '{bucketName}'.";
                },
                "UploadFile");
        }*/ //working file with log 
        public async Task<string> UploadFileAsync(
    IFormFile file,
    string bucketName)
        {
            // Validate input
            _fileValidation.ValidateBucketName(bucketName);
            _fileValidation.ValidateFileType(file);

            return await _exceptionService.ExecuteAsync(
                async () =>
                {
                    string fileName = Path.GetFileName(file.FileName);

                    // Check whether file already exists
                    bool exists = await _fileValidation.FileExistsAsync(
                        bucketName,
                        fileName);

                    if (exists)
                    {
                        _logger.LogWarning(
                            $"Upload rejected: {fileName} already exists.");

                        throw new InvalidOperationException(
                            $"File '{fileName}' already exists.");
                    }

                    _logger.LogInformation(
                        $"Starting upload: {fileName}");

                    using var stream = file.OpenReadStream();

                    var request = new PutObjectRequest
                    {
                        BucketName = bucketName,
                        Key = fileName,
                        InputStream = stream,
                        ContentType = "image/jpeg"
                    };

                    var response = await _s3Client.PutObjectAsync(request);

                    if (response.HttpStatusCode != HttpStatusCode.OK)
                    {
                        throw new InvalidOperationException(
                            $"Upload failed: {response.HttpStatusCode}");
                    }

                    _logger.LogInformation(
                        $"Upload successful: {fileName}");

                    return $"File '{fileName}' uploaded successfully.";
                },
                "UploadFile");
        }
        // Download file
        public async Task<Stream> DownloadFileAsync(
            string bucketName,
            string fileName)
        {
            if (string.IsNullOrWhiteSpace(bucketName) ||
                string.IsNullOrWhiteSpace(fileName))
            {
                _logger.LogWarning(
                    "Download failed: Bucket name or file name is empty.");

                throw new ArgumentException(
                    "Bucket name and file name are required.");
            }

            try
            {
                _logger.LogInformation(
                    $"Starting download: {fileName} from {bucketName}");

                var request = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = fileName
                };

                var response = await _s3Client.GetObjectAsync(request);

                _logger.LogInformation(
                    $"Download started successfully: {fileName}");

                // Stream is disposed by the caller
                return response.ResponseStream;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"Download failed: {fileName} from {bucketName}",
                    ex);

                throw;
            }
        }
     
        // Delete file
        public async Task<string> DeleteFileAsync(
            string bucketName,
            string fileName)
        {
            if (string.IsNullOrWhiteSpace(bucketName) ||
                string.IsNullOrWhiteSpace(fileName))
            {
                _logger.LogWarning(
                    "Delete failed: Bucket name or file name is empty.");

                throw new ArgumentException(
                    "Bucket name and file name are required.");
            }

            try
            {
                _logger.LogInformation(
                    $"Starting delete: {fileName} from {bucketName}");

                var request = new DeleteObjectRequest
                {
                    BucketName = bucketName,
                    Key = fileName
                };

                await _s3Client.DeleteObjectAsync(request);

                _logger.LogInformation(
                    $"Delete request completed: {fileName}");

                return $"File '{fileName}' deleted successfully from bucket '{bucketName}'.";
            }
            catch (AmazonS3Exception ex)
            {
                _logger.LogError(
                    $"AWS S3 delete failed: {fileName}",
                    ex);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"Unexpected delete error: {fileName}",
                    ex);

                throw;
            }
        }



    }
}
  