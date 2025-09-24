using Microsoft.AspNetCore.Mvc;

namespace StorageDemo.DataAccess
{
    public interface IBlobStorage
    {
        Task<FileContentResult> DownloadFileAsync(string url);
        Task<string> UploadFileAsync(IFormFile file);
    }
}