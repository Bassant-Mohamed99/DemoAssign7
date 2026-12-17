namespace DemoAssign2.Services.interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName,string folderName ,CancellationToken ct = default);
        bool Delete(string filePath, string folderName);
        (Stream Stream,string ContentType)? GetFile(string filePath, string folderName);
    }
}
