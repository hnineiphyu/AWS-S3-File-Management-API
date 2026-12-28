namespace S3.Demo.Test.Interfaces
{
    public interface IAppLogger
    {
        void LogInformation(string message);
        void LogWarning(string message);
        void LogError(string message, Exception ex);
    }
}
