using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StorageDemo.Options;

namespace StorageDemo.DataAccess
{
    public class BlobStorage : IBlobStorage
    {
        // Holds the blob storage configuration settings 
        private readonly BlobStorageOptions _blobStorage;

        // Constructor 
        public BlobStorage(IOptions<BlobStorageOptions> blobStorage)
        {
            _blobStorage = blobStorage.Value;
        }

        // UploadFileAsync Allow you to Upload a File 
        public async Task<string> UploadFileAsync(IFormFile file)
        {
            BlobContainerClient containerClient = new(
                _blobStorage.ConnectionString,
                _blobStorage.ContainerName);

            // If container doesn't exist create one 
            await containerClient.CreateIfNotExistsAsync();

            // Setting up the secure policy for the container to no public access with PublicAccessType.None
            // User will not be able to access files inside just the URL 
            await containerClient.SetAccessPolicyAsync(
                Azure.Storage.Blobs.Models.PublicAccessType.None);


            // references the specifc file inside that container
            BlobClient blobClient = containerClient.GetBlobClient(file.FileName);

            // stream will close when we finish our method
            await using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, true);

            // URI uniform resource indicator 
            return blobClient.Uri.ToString();
        }

        // DownloadFileAsync Allow you to Download a File, after uploading 
        public async Task<FileContentResult> DownloadFileAsync(string url)
        {
            Uri blobUri = new(url);
            StorageSharedKeyCredential credential = new(
                _blobStorage.StorageAccountName,
                _blobStorage.StorageAccountKey);

            // we have the blobUri and we have the credential so return our blobClient
            BlobClient blobClient = new(blobUri, credential);

            var downloadRespone = await blobClient.DownloadStreamingAsync();

            using MemoryStream memoryStream = new();
            await downloadRespone.Value.Content.CopyToAsync(memoryStream);

            // allow us to return stream
            memoryStream.Position = 0;

            return new FileContentResult(
                memoryStream.ToArray(),
                downloadRespone.Value.Details.ContentType)
            {
                FileDownloadName = blobUri.Segments.Last()
            };
        }
    }
}
