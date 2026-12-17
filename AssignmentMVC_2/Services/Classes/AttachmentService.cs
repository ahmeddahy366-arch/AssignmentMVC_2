using AssignmentMVC_2.Services.Interfaces;
using System.Drawing;

namespace AssignmentMVC_2.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _env;
        public AttachmentService(IWebHostEnvironment Env)
        {
            _env = Env;
        }
        private const long MaxValueSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExetention = { ".jpg", ".png", ".jpeg" };

        public async Task<string?> UploadeFile(Stream streamFile, string FileName, string FolderName, CancellationToken ct = default)
        {
            if (streamFile is null || !streamFile.CanRead) return null;
            if (streamFile.Length == 0) return null;
            if (streamFile.Length > MaxValueSize) return null;

            var extension = Path.GetExtension(FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExetention.Contains(extension)) return null;

            var UniqName = $"{Guid.NewGuid()}{FileName}";

            var FolderPath = GetFolderPath(FolderName);
            Directory.CreateDirectory(FolderPath);


            var FileFullPath = Path.Combine(FolderPath, UniqName);


            try
            {


                using var stream = new FileStream(FileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await streamFile.CopyToAsync(stream, ct);
                return UniqName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;


            }

        }

        private string GetFolderPath(string FolderName)
        {
            return Path.Combine(_env.ContentRootPath, FolderName);

        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) && string.IsNullOrEmpty(folderName)) return false;

            var AllPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(AllPath)) return false;
              File.Delete(AllPath);
            return true;
            
        }

        public (Stream fileStream, string contentType)? Getfile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var FullPath = Path.Combine(GetFolderPath(folderName),Path.GetFileName(fileName));
        var contenType = Path.GetExtension(FullPath).ToLowerInvariant() switch
            {
                ".jpg" or".jpeg"=>"Image/jpeg",
                ".png"=>"Image/png",
                _=>"application/octet-stream"
            };
            if (!File.Exists(FullPath)) return null;
            var stream = new FileStream(FullPath,FileMode.Open,FileAccess.Read,FileShare.Read);

            return (stream, contenType);

        }
    }
}
 