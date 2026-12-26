using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Services
{
    public class ImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly HttpClient _httpClient;

        public ImageService(IWebHostEnvironment webHostEnvironment , HttpClient httpClient)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpClient = httpClient;
        }

        private static readonly List<string> AllowExtensions = new List<string>()
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
        };

        public string Save(IFormFile file, string productType, string ean)
        {
            if (file.Length > 5 * 1024 * 1024)
                throw new InvalidDataException("Image trop volumineuse");

            string extension = Path.GetExtension(file.FileName).ToLower();

            if (!AllowExtensions.Contains(extension))
                throw new InvalidDataException("Extension de fichier non autorisée");

            string uploadsPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", productType);

            Directory.CreateDirectory(uploadsPath);

            string fileName = $"{ean}{extension}";
            string filePath = Path.Combine(uploadsPath, fileName);

            Stream stream = new FileStream(filePath, FileMode.CreateNew);

            file.CopyTo(stream);

            stream.Dispose();

            return $"/uploads/{productType}/{fileName}";
        }

        public void Delete(string imagePath, string productType)
        {
            if(imagePath.StartsWith("/uploads"))
            {
                string fileName = Path.GetFileName(imagePath);

                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", productType, fileName);

                if(File.Exists(filePath))
                    File.Delete(filePath);
            }
        }
        public string CoverExistOpenLibrary(string isbn)
        {
            string url = $"https://covers.openlibrary.org/b/isbn/{isbn}-L.jpg?default=false";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            using var response = _httpClient.Send(request);

            return response.IsSuccessStatusCode ? url : "";
        }
    }
}
