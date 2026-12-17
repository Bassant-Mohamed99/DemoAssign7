using DemoAssign2.Services.interfaces;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace DemoAssign2.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB\
        private static readonly string[] AllowedExtentions = { ".jpg", ".jpeg", ".png"};
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment env,ILogger<AttachmentService> logger)
        {
            _environment = env;
            _logger = logger ;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || fileStream.CanRead) return null;
            
             if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("Rejected upload file too large.");
                return null;
            }
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if(string.IsNullOrEmpty(extension) || !AllowedExtentions.Contains(extension))
            {
                _logger.LogWarning("Rejected upload wrong file extension.");

                return null;
            }
            var UploadFolder = GetFolderPath(folderName);
            Directory.CreateDirectory(UploadFolder);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(UploadFolder, storedFileName);
            try
            {

                await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                    
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "failed to upload file.");
                return null;
            }
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete attachment{File}.", fileName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if(string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath=Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if(!File.Exists(fullPath)) return null;
            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }

       private string GetFolderPath(string folderName) => Path.Combine(_environment.ContentRootPath,folderName);
    }
}
