using System.ComponentModel.DataAnnotations;

namespace SmartLibrary.SmartLibraryManagement.Models.Entities
{
        public class Loan
        {
            public int FineId { get; set; }
            public int LoanId { get; set; }
            public int BookId { get; set; }
            public int UserId { get; set; }
            public DateTime BorrowedAt { get; set; } 
            public DateTime DueAt { get; set; }
            public DateTime? ReturnedAt { get; set; }

            public string UserRole { get; set; } 
            public string UserName { get; set; } 
        }
}
