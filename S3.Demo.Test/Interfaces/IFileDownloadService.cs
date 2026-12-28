namespace S3.Demo.Test.Interfaces
{
    public interface IFileDownloadService
    {
       Task<Stream> DownloadFileAsync(
       string bucketName,
       string fileName);
    }
}
