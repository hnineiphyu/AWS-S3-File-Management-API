
using Amazon.S3;
using S3.Demo.Test.Interfaces;

namespace S3.Demo.Test.Services
{
    public class ExceptionService : IExceptionService
    {
        private readonly ILogger<ExceptionService> _logger;

        public ExceptionService(
            ILogger<ExceptionService> logger)
        {
            _logger = logger;
        }

        public async Task<T> ExecuteAsync<T>(
            Func<Task<T>> operation,
            string operationName)
        {
            try
            {
                return await operation();
            }
            catch (AmazonS3Exception ex)
            {
                _logger.LogError(
                    ex,
                    "AWS S3 error during {Operation}. Code: {ErrorCode}",
                    operationName,
                    ex.ErrorCode);

                throw;
            }
            catch (ArgumentException)
            {
                // Validation errors are handled by middleware.
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error during {Operation}",
                    operationName);

                throw;
            }
        }
    }
}
