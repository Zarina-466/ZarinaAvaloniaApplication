using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class Service
{
    public int ServiceId { get; set; }

    public int ServiceTypeId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? PhotoUrl { get; set; }

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public bool IsHoliday { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<ServiceCollection> ServiceCollections { get; set; } = new List<ServiceCollection>();

    public virtual ServiceType ServiceType { get; set; } = null!;
}
