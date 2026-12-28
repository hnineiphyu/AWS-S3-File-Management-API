using Amazon.S3;
using Amazon.S3.Model;
using System.Net;
using S3.Demo.Test.Interfaces;

namespace S3.Demo.Test.Services
{
    public class FileValidationService : IFileValidation
    {
        private readonly IAmazonS3 _s3Client;

        public FileValidationService(IAmazonS3 s3Client)
        {
            _s3Client = s3Client;
        }

        // 1. Validate bucket name
        public void ValidateBucketName(string? bucketName)
        {
            if (string.IsNullOrWhiteSpace(bucketName))
            {
                throw new ArgumentException(
                    "Bucket name cannot be null or empty.",
                    nameof(bucketName));
            }
        }

        // 2. Validate file type - JPG only
        public void ValidateFileType(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException(
                    "File is required for upload.");
            }

            string extension = Path.GetExtension(file.FileName);

            if (!string.Equals(
                extension,
                ".jpg",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Only JPG files are allowed.");
            }
        }

        // 3. Check file existence in AWS S3
        public async Task<bool> FileExistsAsync(
            string bucketName,
            string fileName)
        {
            ValidateBucketName(bucketName);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException(
                    "File name cannot be null or empty.",
                    nameof(fileName));
            }

            try
            {
                var request = new GetObjectMetadataRequest
                {
                    BucketName = bucketName,
                    Key = fileName
                };

                await _s3Client.GetObjectMetadataAsync(request);

                return true;
            }
            catch (AmazonS3Exception ex)
                when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
        }
    }
}