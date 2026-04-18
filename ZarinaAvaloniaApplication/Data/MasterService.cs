using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class MasterService
{
    public int MasterServiceId { get; set; }

    public int MasterId { get; set; }

    public int ServiceId { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Master { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
