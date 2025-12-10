namespace TestProject.Models
{
    public class SearchResult
    {
        public DirectoryInfo[] Directories { get; set; }

        public FileInfo[] Files { get; set; }

        public SearchResult(DirectoryInfo[] directories, FileInfo[] files)
        {
            Directories = directories;
            Files = files;
        }
    }
}
