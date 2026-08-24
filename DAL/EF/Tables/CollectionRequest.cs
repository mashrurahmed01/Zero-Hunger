using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class CollectionRequest
{
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public int EmployeeId { get; set; }

    public string FoodDescription { get; set; } = null!;

    public decimal Quantity { get; set; }

    public DateTime PreserveUntil { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime AcceptedAt { get; set; }

    public DateTime CollectedAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public virtual Distribution? Distribution { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Restaurant Restaurant { get; set; } = null!;
}
