namespace StudentTeacherManagement.API.Models;
public class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public string Role { get; set; } = "Student";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<ManagedRecord> CreatedRecords { get; set; } = new List<ManagedRecord>();
}
