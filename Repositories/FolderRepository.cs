using TestProject.Interfaces;
using TestProject.Models;

namespace TestProject.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        public async Task<byte[]> DownloadFileAsync(string fullName)
        {
            using StreamReader reader = new(fullName);
            byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(reader.ReadToEnd());
            return await Task.FromResult(fileBytes);
        }

        public async Task<DirectoryInfo> GetDirectoryAsync(string path)
        {
            return await Task.FromResult(new DirectoryInfo(path));
        }

        public async Task<SearchResult> SearchDirectoryAsync(string path, string keyword)
        {
            DirectoryInfo directory = new(path);

            DirectoryInfo[] directories = directory.GetDirectories("*"+keyword+"*", SearchOption.AllDirectories);
            FileInfo[] files = directory.GetFiles("*" + keyword + "*", SearchOption.AllDirectories);

            return await Task.FromResult(new SearchResult(directories, files));
        }

        public async Task<SearchResult> SearchDirectoryAsync(DirectoryInfo directory, string keyword)
        {
            DirectoryInfo[] directories = directory.GetDirectories("*" + keyword + "*", SearchOption.AllDirectories);
            FileInfo[] files = directory.GetFiles("*" + keyword + "*", SearchOption.AllDirectories);
            //Another option here for better performance would be to use LINQ with EnumerateFiles and EnumerateDirectories
            //but we lose details of DirectoryInfo and FileInfo objects

            return await Task.FromResult(new SearchResult(directories, files));
        }

        public async Task<DirectoryInfo> UploadFileAsync(string path, IFormFile file)
        {
            string timestamp = DateTime.Now.ToString("yyy-MM-dd-hh-mm-ss"); //quick unique file name generation
            string fileExt = file.FileName.Split(".").Last();
            string fileName = file.FileName.Replace("." + fileExt, ""); //remove extension from original file name
                                                                        //we run the risk of uploading a file with a name that's too long
            using FileStream stream = File.Create(Path.Combine(path, fileName + "_" + timestamp + "." + fileExt));
            await Task.FromResult(file.CopyToAsync(stream));

            return await Task.FromResult(new DirectoryInfo(path));
        }
    }
}
