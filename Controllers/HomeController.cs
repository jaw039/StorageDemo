using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StorageDemo.DataAccess;
using StorageDemo.Models;

namespace StorageDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlobStorage _blobs;
        public HomeController(IBlobStorage blobs)
        {
            _blobs = blobs;
        }

        public IActionResult Index()
        {
            // return an empty index model
            return View(new IndexModel());
        }

        /// <summary>
        /// Handle the HTTP POst request to upload a file to Azure Blob Storage
        /// </summary>
        // if we dont upload a file,print out a message message
        // If we do upload is successful, the model will contain the blob's url
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            IndexModel model = new();

            if (file is null || file.Length == 0)
            {
                model.PageErros.Add("Your file is missing. Please upload a file.");
                return View("Index", model);
            }

            string blobUri = await _blobs.UploadFileAsync(file);

            model.FileUrl = blobUri;

            return View("Index", model);
        }

        [HttpPost]
        public async Task<IActionResult> GetFile(string fileUrl)
        {
            IndexModel model = new();

            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                model.PageErros.Add("URL is Missing. Please provide a file URL");
                return View("Index", model);
            }

            var blob = await _blobs.DownloadFileAsync(fileUrl);

            // The DownloadFileAsync method will return a FileContentResult
            // which can be directly returned from the controller action.
            // This will stream/downlaod the file down to the user's browser.
            return blob;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
