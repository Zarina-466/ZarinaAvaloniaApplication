using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class ServiceType
{
    public int ServiceTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
