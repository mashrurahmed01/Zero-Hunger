using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Distribution
{
    public int Id { get; set; }

    public int CollectRequestId { get; set; }

    public string Location { get; set; } = null!;

    public DateTime DistributedAt { get; set; }

    public string Notes { get; set; } = null!;

    public virtual CollectionRequest CollectRequest { get; set; } = null!;
}
