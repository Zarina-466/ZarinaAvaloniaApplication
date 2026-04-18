using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class ServiceCollection
{
    public int ServiceCollectionId { get; set; }

    public int ServiceId { get; set; }

    public int CollectionId { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Collection Collection { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
