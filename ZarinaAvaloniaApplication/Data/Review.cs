using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class Review
{
    public int ReviewId { get; set; }

    public int AuthorUserId { get; set; }

    public int AppointmentId { get; set; }

    public int? ServiceId { get; set; }

    public int? MasterId { get; set; }

    public short Rating { get; set; }

    public string? ReviewText { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual User AuthorUser { get; set; } = null!;

    public virtual User? Master { get; set; }

    public virtual Service? Service { get; set; }
}
