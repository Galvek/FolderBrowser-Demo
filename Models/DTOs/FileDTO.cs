namespace TestProject.Models.DTOs
{
    /// <summary>
    /// DTO - Data Transfer Object, allows for a safe object to send to the client
    /// </summary>
    public class FileDTO
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public long SizeBytes { get; set; } = 0;

        public FileDTO(FileInfo fileInfo)
        {
            Name = fileInfo.Name;
            FullName = fileInfo.FullName;
            SizeBytes = fileInfo.Length;
        }
    }
}
