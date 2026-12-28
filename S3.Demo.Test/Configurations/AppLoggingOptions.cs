namespace S3.Demo.Test.Configurations
{
    public class AppLoggingOptions
    {
        public const string SectionName = "AppLogging";

        public string LogDirectory { get; set; } = "Logs";

        public string ProcessFileName { get; set; } = "process-.log";

        public string ErrorFileName { get; set; } = "error-.log";

        public int RetainedFileCountLimit { get; set; } = 30;
    }
}
