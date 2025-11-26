using System.ComponentModel.DataAnnotations;

namespace SmartLibrary.SmartLibraryManagement.Models.Entities
{
    public class Student : User
    {
        
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public  int MaxBorrowDays => 14;
        public  int MaxBooksAllowed => 3;
    }
}