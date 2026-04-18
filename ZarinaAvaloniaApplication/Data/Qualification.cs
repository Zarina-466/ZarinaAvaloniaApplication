using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class Qualification
{
    public int QualificationId { get; set; }

    public string QualificationName { get; set; } = null!;

    public short LevelNum { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<QualificationRequest> QualificationRequestFromQualifications { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<QualificationRequest> QualificationRequestToQualifications { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
