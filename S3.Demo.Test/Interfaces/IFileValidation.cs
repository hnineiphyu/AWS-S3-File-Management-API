namespace S3.Demo.Test.Interfaces
{
    public interface IFileValidation
    {
        void ValidateBucketName(string? bucketName);

        void ValidateFileType(IFormFile file);

        Task<bool> FileExistsAsync(
            string bucketName,
            string fileName);
    }
}