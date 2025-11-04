using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;

namespace EventEaseSystem.Services
{
    public class AzureBlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string? _containerName;
        private readonly string? _baseUrl;
        private readonly int _maxFileSizeMB;
        private readonly string[]? _allowedImageTypes;

        public AzureBlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureStorage:ConnectionString"];
            _blobServiceClient = new BlobServiceClient(connectionString);
            _containerName = configuration["AzureStorage:ContainerName"];
            _baseUrl = configuration["AzureStorage:BaseUrl"];
            _maxFileSizeMB = int.Parse(configuration["AzureStorage:MaxFileSizeMB"] ?? "5");
            _allowedImageTypes = configuration.GetSection("AzureStorage:AllowedImageTypes")
                .Get<string[]>();
        }

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType)
        {
            if (fileStream.Length > _maxFileSizeMB * 1024 * 1024)
            {
                throw new InvalidOperationException($"File size exceeds maximum allowed size of {_maxFileSizeMB}MB");
            }

            if (!_allowedImageTypes?.Contains(contentType.ToLower()) ?? false)
            {
                throw new InvalidOperationException($"Invalid file type. Allowed types: {string.Join(", ", _allowedImageTypes ?? Array.Empty<string>())}");
            }

            if (_containerName == null || _baseUrl == null)
            {
                throw new InvalidOperationException("Azure Storage configuration is not properly set up");
            }

            await CreateContainerIfNotExistsAsync();

            var blobClient = _blobServiceClient.GetBlobContainerClient(_containerName)
                .GetBlobClient(fileName);

            await blobClient.UploadAsync(fileStream);

            return _baseUrl + fileName;
        }

        public async Task DeleteImageAsync(string fileName)
        {
            if (_containerName == null)
            {
                throw new InvalidOperationException("Azure Storage configuration is not properly set up");
            }

            var blobClient = _blobServiceClient.GetBlobContainerClient(_containerName)
                .GetBlobClient(fileName);

            await blobClient.DeleteIfExistsAsync();
        }

        private async Task CreateContainerIfNotExistsAsync()
        {
            if (_containerName == null)
            {
                throw new InvalidOperationException("Azure Storage configuration is not properly set up");
            }

            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
        }

        public interface IAzureBlobStorageService
        {
            Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);



        }
    }

}