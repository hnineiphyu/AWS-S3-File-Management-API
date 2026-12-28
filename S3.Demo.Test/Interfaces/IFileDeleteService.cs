namespace S3.Demo.Test.Interfaces
{
    public interface IFileDeleteService
    {
     Task<string> DeleteFileAsync(
     string bucketName,
     string fileName);
    }
}
