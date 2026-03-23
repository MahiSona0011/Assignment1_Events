using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;

namespace Assignment1_Events.Data
{
    public class BlobStorageService
    {
        private readonly string _conn;
        private readonly string _container;

        public BlobStorageService(IConfiguration config)
        {
            _conn = config["BlobStorage:ConnectionString"] ?? "";
            _container = config["BlobStorage:ContainerName"] ?? "";
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
        {
            if (string.IsNullOrWhiteSpace(_conn) || string.IsNullOrWhiteSpace(_container))
                throw new InvalidOperationException("Blob storage settings missing.");

            var blobServiceClient = new BlobServiceClient(_conn);
            var containerClient = blobServiceClient.GetBlobContainerClient(_container);

            await containerClient.CreateIfNotExistsAsync();

            string ext = Path.GetExtension(fileName);
            string blobName = $"{Guid.NewGuid():N}{ext}";

            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.UploadAsync(fileStream, new BlobHttpHeaders
            {
                ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType
            });

            // Return SAS URL (works even when anonymous access is disabled)
            return GenerateReadOnlySasUrl(blobClient, daysValid: 365);
        }

        private static string GenerateReadOnlySasUrl(Azure.Storage.Blobs.BlobClient blobClient, int daysValid)
        {
            if (!blobClient.CanGenerateSasUri)
                return blobClient.Uri.ToString();

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = blobClient.BlobContainerName,
                BlobName = blobClient.Name,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddDays(daysValid)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);
            return blobClient.GenerateSasUri(sasBuilder).ToString();
        }
    }
}