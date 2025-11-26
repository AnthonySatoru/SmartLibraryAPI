using System.ComponentModel.DataAnnotations;

namespace SmartLibrary.SmartLibraryManagement.Models.Entities
{
    public class Fine
    {
        
        public int FineId { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; } = false;

    }
}
