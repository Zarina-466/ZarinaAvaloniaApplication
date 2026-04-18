using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class QualificationRequest
{
    public int RequestId { get; set; }

    public int MasterId { get; set; }

    public int FromQualificationId { get; set; }

    public int ToQualificationId { get; set; }

    public string Status { get; set; } = null!;

    public int? ModeratorId { get; set; }

    public string? Comment { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Qualification FromQualification { get; set; } = null!;

    public virtual User Master { get; set; } = null!;

    public virtual User? Moderator { get; set; }

    public virtual Qualification ToQualification { get; set; } = null!;
}
