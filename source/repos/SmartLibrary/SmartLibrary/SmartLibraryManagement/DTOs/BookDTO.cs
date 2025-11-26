namespace SmartLibrary.SmartLibraryManagement.DTOs
{
    public class BookDTO
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }
    }
}
