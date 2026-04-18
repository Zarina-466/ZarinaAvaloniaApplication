using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int ClientId { get; set; }

    public int MasterId { get; set; }

    public int ServiceId { get; set; }

    public DateTime AppointmentAt { get; set; }

    public DateOnly QueueDate { get; set; }

    public int QueueNumber { get; set; }

    public string Status { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual User Master { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Service Service { get; set; } = null!;
}
