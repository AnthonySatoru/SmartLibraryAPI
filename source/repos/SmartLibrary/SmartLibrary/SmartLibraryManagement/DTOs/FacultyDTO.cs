using System.Data;

namespace SmartLibrary.SmartLibraryManagement.DTOs
{
    public class FacultyDTO : UserDTO
    {
        public int FacultyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public override int MaxBorrowDays => 28;
        public override int MaxBooksAllowed => 6;
        public FacultyDTO() { Role = "Faculty"; }
    }
}
