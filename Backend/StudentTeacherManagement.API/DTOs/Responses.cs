namespace StudentTeacherManagement.API.DTOs;
public record AuthResponse(string Token, DateTime ExpiresAtUtc, int UserId, string Name, string Email, string Role);
public record UserResponse(int UserId, string Name, DateOnly DateOfBirth, string Email, string Role);
public record RecordResponse(int RecordId, string Title, string? Description, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc, string CreatedBy);
