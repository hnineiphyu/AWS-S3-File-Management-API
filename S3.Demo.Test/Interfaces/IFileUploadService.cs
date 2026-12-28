namespace S3.Demo.Test.Interfaces
{
    public interface IFileUploadService
    {
       Task<string> UploadFileAsync(
       IFormFile file,
       string bucketName);
    }
}
