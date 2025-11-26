namespace SmartLibrary.SmartLibraryManagement.DTOs
{
    public class UserDTO
    {
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Role { get;  set; }
    public virtual int MaxBorrowDays { get; } = 14;
    public virtual int MaxBooksAllowed { get; } = 3;
    }
}
