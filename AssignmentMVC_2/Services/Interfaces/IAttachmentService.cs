namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IAttachmentService
    {

        Task<string?> UploadeFile(Stream streamFile, string FileName, string FolderName, CancellationToken ct = default);

         bool Delete(string fileName,string folderName);
        (Stream fileStream, string contentType)? Getfile(string fileName, string folderName);
    }
}
