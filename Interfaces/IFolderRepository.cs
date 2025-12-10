using TestProject.Models;

namespace TestProject.Interfaces
{
    public interface IFolderRepository
    {
        Task<DirectoryInfo> GetDirectoryAsync(string path);
        Task<byte[]> DownloadFileAsync(string fullName);
        Task<DirectoryInfo> UploadFileAsync(string path, IFormFile file);
        Task<SearchResult> SearchDirectoryAsync(string path, string keyword);
        Task<SearchResult> SearchDirectoryAsync(DirectoryInfo directory, string keyword);
    }
}
