using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class Collection
{
    public int CollectionId { get; set; }

    public string CollectionName { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<ServiceCollection> ServiceCollections { get; set; } = new List<ServiceCollection>();
}
