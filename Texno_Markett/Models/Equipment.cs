using System;
using System.Collections.Generic;

namespace Texno_Markett.Models;

public partial class Equipment
{
    public int EquipmentId { get; set; }

    public string? InventoryNumber { get; set; } 

    public string? Name { get; set; }

    public int CategoryId { get; set; }

    public int StatusId { get; set; }

    public int LocationId { get; set; }

    public int ResponsibleId { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public decimal Price { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Location Location { get; set; } = null!;

    public virtual Responsible Responsible { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
