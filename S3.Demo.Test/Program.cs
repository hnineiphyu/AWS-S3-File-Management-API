using Amazon.Extensions.NETCore.Setup;
using Amazon.S3;
using Microsoft.Extensions.Configuration;
using S3.Demo.Test.Configurations;
using S3.Demo.Test.Interfaces;
using S3.Demo.Test.Logging;
using S3.Demo.Test.Services;
using Serilog;
using Serilog.Events;


var builder = WebApplication.CreateBuilder(args);

// Read logging configuration
var loggingOptions = builder.Configuration
    .GetSection(AppLoggingOptions.SectionName)
    .Get<AppLoggingOptions>()
    ?? throw new InvalidOperationException(
        "AppLogging configuration is missing.");

// Validate configuration
if (string.IsNullOrWhiteSpace(loggingOptions.LogDirectory))
{
    throw new InvalidOperationException(
        "Log directory must be configured.");
}

if (string.IsNullOrWhiteSpace(loggingOptions.ProcessFileName) ||
    string.IsNullOrWhiteSpace(loggingOptions.ErrorFileName))
{
    throw new InvalidOperationException(
        "Log file names must be configured.");
}

if (loggingOptions.RetainedFileCountLimit < 1)
{
    throw new InvalidOperationException(
        "RetainedFileCountLimit must be greater than zero.");
}

// Resolve configured directory
string logDirectory = Path.GetFullPath(
    Path.IsPathRooted(loggingOptions.LogDirectory)
        ? loggingOptions.LogDirectory
        : Path.Combine(
            builder.Environment.ContentRootPath,
            loggingOptions.LogDirectory));

// Create directory if it doesn't exist
Directory.CreateDirectory(logDirectory);

// Define log paths
string processLogPath = Path.Combine(
    logDirectory,
    loggingOptions.ProcessFileName);

string errorLogPath = Path.Combine(
    logDirectory,
    loggingOptions.ErrorFileName);

// Configure Serilog
builder.Host.UseSerilog((context, services, config) =>
{
    config
        .MinimumLevel.Information()

        // Process log
        .WriteTo.Logger(lc => lc
            .Filter.ByIncludingOnly(e =>
                e.Level == LogEventLevel.Information)
            .WriteTo.File(
                processLogPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit:
                    loggingOptions.RetainedFileCountLimit))

        // Error log
        .WriteTo.Logger(lc => lc
            .Filter.ByIncludingOnly(e =>
                e.Level >= LogEventLevel.Error)
            .WriteTo.File(
                errorLogPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit:
                    loggingOptions.RetainedFileCountLimit));
});



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonS3>();
// Dependency injection for S3FileStorageService
// Register S3FileStorage Serrvice
builder.Services.AddScoped<S3FileStorageService>();
//register upload, download and delete interfaces 
builder.Services.AddScoped<IFileUploadService, S3FileStorageService>();
builder.Services.AddScoped<IFileDownloadService, S3FileStorageService>();
builder.Services.AddScoped<IFileDeleteService, S3FileStorageService>();
builder.Services.AddScoped<IFileValidation, FileValidationService>();



// Dependcy injection for S3FileStorageService
builder.Services.AddScoped<IExceptionService, ExceptionService>();
builder.Services.AddScoped<IAppLogger, AppLogger>();
var app = builder.Build();
//logging test 
//app.Logger.LogInformation("Application started at {Time}", DateTime.UtcNow);
//app.Logger.LogError("This is a test error log at {Time}", DateTime.UtcNow);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

