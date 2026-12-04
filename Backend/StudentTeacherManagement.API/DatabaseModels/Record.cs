using System;
using System.Collections.Generic;

namespace StudentTeacherManagement.API.DatabaseModels;

public partial class Record
{
    public int RecordId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public int CreatedByUserId { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;
}
