using System;
using System.Collections.Generic;

namespace StudentTeacherManagement.API.DatabaseModels;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Role { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<Record> Records { get; set; } = new List<Record>();
}
