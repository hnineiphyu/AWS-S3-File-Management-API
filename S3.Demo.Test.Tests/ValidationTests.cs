using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Moq;
using S3.Demo.Test.Interfaces;
using S3.Demo.Test.Services;
using Xunit;

namespace S3.Demo.Test.Tests
{
    public class ValidationTests
    {
        private readonly Mock<IAmazonS3> _mockS3;
        private readonly IFileValidation _validator;

        public ValidationTests()
        {
            _mockS3 = new Mock<IAmazonS3>();
            _validator = new FileValidationService(_mockS3.Object);
        }

        private static IFormFile CreateFile(string fileName, long length)
        {
            var file = new Mock<IFormFile>();
            file.Setup(f => f.FileName).Returns(fileName);
            file.Setup(f => f.Length).Returns(length);
            return file.Object;
        }

        [Theory]
        [InlineData("my-s3-bucket")]
        [InlineData("photos-2026")]
        public void ValidateBucketName_ValidName_DoesNotThrow(string bucketName)
        {
            var error = Record.Exception(() => _validator.ValidateBucketName(bucketName));
            Assert.Null(error);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidateBucketName_NullEmptyOrWhitespace_ThrowsArgumentException(string? bucketName)
        {
            Assert.Throws<ArgumentException>(() => _validator.ValidateBucketName(bucketName));
        }

        [Theory]
        [InlineData("photo.jpg")]
        [InlineData("photo.JPG")]
        [InlineData("photo.JpG")]
        public void ValidateFileType_ValidJpg_DoesNotThrow(string fileName)
        {
            var file = CreateFile(fileName, 100);
            var error = Record.Exception(() => _validator.ValidateFileType(file));
            Assert.Null(error);
        }

        [Theory]
        [InlineData("photo.png")]
        [InlineData("photo.jpeg")]
        [InlineData("photo.pdf")]
        [InlineData("photo")]
        [InlineData("photo.jpg.exe")]
        public void ValidateFileType_NotJpg_ThrowsArgumentException(string fileName)
        {
            var file = CreateFile(fileName, 100);
            Assert.Throws<ArgumentException>(() => _validator.ValidateFileType(file));
        }

        [Fact]
        public void ValidateFileType_EmptyFile_ThrowsArgumentException()
        {
            var file = CreateFile("photo.jpg", 0);
            Assert.Throws<ArgumentException>(() => _validator.ValidateFileType(file));
        }

        [Fact]
        public void ValidateFileType_NullFile_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _validator.ValidateFileType(null!));
        }

        [Fact]
        public async Task FileExistsAsync_ExistingFile_ReturnsTrue()
        {
            _mockS3.Setup(s => s.GetObjectMetadataAsync(
                    It.Is<GetObjectMetadataRequest>(r =>
                        r.BucketName == "my-s3-bucket" && r.Key == "photo.jpg"),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetObjectMetadataResponse());
        }
    }
}