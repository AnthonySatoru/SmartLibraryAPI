namespace SmartLibrary.SmartLibraryManagement.DTOs
{
    public class StudentDTO : UserDTO
    {
    public int StudentId { get; set; }
    public string StudentNumber { get; set; }

    public override int MaxBorrowDays => 14;
    public override int MaxBooksAllowed => 3;
    public StudentDTO() { Role = "Student"; }
    }
}
