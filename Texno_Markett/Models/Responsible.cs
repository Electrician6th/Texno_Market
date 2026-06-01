using System;
using System.Collections.Generic;

namespace Texno_Markett.Models;

public partial class Responsible
{
    public int ResponsibleId { get; set; }

    public string? Name { get; set; }

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
