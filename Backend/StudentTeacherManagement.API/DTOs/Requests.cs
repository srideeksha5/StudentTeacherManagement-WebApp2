using System.ComponentModel.DataAnnotations;
namespace StudentTeacherManagement.API.DTOs;
public record RegisterRequest(
    [Required, StringLength(120, MinimumLength=2)] string Name,
    [Required] DateOnly DateOfBirth,
    [Required, RegularExpression("^(Student|Teacher)$")] string Designation,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, MinLength(8), StringLength(100)] string Password);
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record CreateRecordRequest([Required, StringLength(160, MinimumLength=2)] string Title,
    [StringLength(2000)] string? Description);
public record UpdateRecordRequest([Required, StringLength(160, MinimumLength=2)] string Title,
    [StringLength(2000)] string? Description);
