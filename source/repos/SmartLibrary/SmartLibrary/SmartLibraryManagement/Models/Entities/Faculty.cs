using System.ComponentModel.DataAnnotations;

namespace SmartLibrary.SmartLibraryManagement.Models.Entities
{
    
public class Faculty : User
    {
        
        public int FacultyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public override int MaxBorrowDays => 28;
        public override int MaxBooksAllowed => 6;
        public Faculty() { Role = "Faculty"; }
    }
}