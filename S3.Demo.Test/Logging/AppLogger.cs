using S3.Demo.Test.Interfaces;
namespace S3.Demo.Test.Logging
{
    public class AppLogger: IAppLogger
    {

        private readonly ILogger<AppLogger> _logger;
        public AppLogger(ILogger<AppLogger> logger)
        {
            _logger = logger;
        }
        public void LogInformation(string message)
        {
            _logger.LogInformation(message);
        }
        public void LogWarning(string message)
        {
            _logger.LogWarning(message);
        }
        public void LogError(string message, Exception ex)
        {
            _logger.LogError(ex, message);
        }
    }
}
