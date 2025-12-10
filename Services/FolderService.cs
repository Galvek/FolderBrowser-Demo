using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Caching.Memory;
using System.IO;
using TestProject.Interfaces;
using TestProject.Models;

namespace TestProject.Services
{
    public class FolderService : IFolderService
    {
        IFolderRepository _folderRepository;
        IMemoryCache _cache;

        public FolderService(IFolderRepository folderRepository, IMemoryCache cache)
        {
            _folderRepository = folderRepository;
            _cache = cache;
        }

        public async Task<byte[]> DownloadFileAsync(string fullName)
        {
            return await _folderRepository.DownloadFileAsync(fullName);
        }

        public async Task<DirectoryInfo> GetDirectoryAsync(string path)
        {
            string key = $"directory_{path}";
            if (!_cache.TryGetValue(key, out DirectoryInfo directory))
            {
                directory = await _folderRepository.GetDirectoryAsync(path);
                _cache.Set(key, directory, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
            }

            return directory;
        }

        public async Task<SearchResult> SearchDirectoryAsync(string path, string keyword)
        {
            string key = $"directory_{path}";
            if (!_cache.TryGetValue(key, out DirectoryInfo directory))
            {
                directory = await _folderRepository.GetDirectoryAsync(path);
                _cache.Set(key, directory, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
            }

            return await _folderRepository.SearchDirectoryAsync(directory, keyword);
        }

        public async Task<DirectoryInfo> UploadFileAsync(string path, IFormFile file)
        {
            DirectoryInfo directory = await _folderRepository.UploadFileAsync(path, file);

            string key = $"directory_{path}";
            _cache.Set(key, directory, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });

            return directory;
        }
    }
}
