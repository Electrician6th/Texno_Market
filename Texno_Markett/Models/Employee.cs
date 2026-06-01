using System;
using System.Collections.Generic;

namespace Texno_Markett.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public int PositionId { get; set; }

    public string IsActive { get; set; } = null!;

    public virtual Position Position { get; set; } = null!;

    public virtual ICollection<Responsible> Responsibles { get; set; } = new List<Responsible>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
