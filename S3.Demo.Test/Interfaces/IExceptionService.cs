namespace S3.Demo.Test.Interfaces
{
    public interface IExceptionService
    {
        Task<T> ExecuteAsync<T>(
            Func<Task<T>> operation,
            string operationName);
    }
}
