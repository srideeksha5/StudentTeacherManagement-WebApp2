namespace StudentTeacherManagement.API.Models;
public class ManagedRecord
{
    public int RecordId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public int CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }
}
