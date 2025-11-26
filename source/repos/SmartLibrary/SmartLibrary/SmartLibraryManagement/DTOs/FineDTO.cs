using SmartLibrary.SmartLibraryManagement.Models.Entities;
namespace SmartLibrary.SmartLibraryManagement.DTOs
{
    public class FineDTO
    {
        public int FineId { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; } = false;

    }
}
