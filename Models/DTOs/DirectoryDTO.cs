namespace TestProject.Models.DTOs
{
    /// <summary>
    /// DTO - Data Transfer Object, allows for a safe object to send to the client
    /// </summary>
    public class DirectoryDTO
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DirectoryDTO[] SubDirectories { get; set; } = [];

        public FileDTO[] Files { get; set; } = [];
        // Size in bytes
        public long SizeBytes { get; set; } = 0;

        public DirectoryDTO(DirectoryInfo dirInfo)
        {
            Name = dirInfo.Name;
            FullName = dirInfo.FullName;
            SubDirectories = [.. dirInfo.GetDirectories().Select(d => new DirectoryDTO(d))];

            FileInfo[] fileInfos = dirInfo.GetFiles();

            Files = [.. fileInfos.Select(f => new FileDTO(f))];

            SizeBytes = dirInfo.GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        }

        /// <summary>
        /// Constructs a DirectyDTO based on a search result, we want the data flattened
        /// </summary>
        /// <param name="path">Root directory path</param>
        /// <param name="result">Results of the search criteria</param>
        public DirectoryDTO(string path, SearchResult result)
        {
            Name = path;
            FullName = path;

            SubDirectories = [.. result.Directories.Select(d => new DirectoryDTO(d))];
            Files = [.. result.Files.Select(f => new FileDTO(f))];

            SizeBytes = Files.Sum(f => f.SizeBytes);
        }
    }
}
