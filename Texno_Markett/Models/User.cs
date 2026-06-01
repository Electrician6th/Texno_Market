using System;
using System.Collections.Generic;

namespace Texno_Markett.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int EmployeeId { get; set; }

    public int RoleId { get; set; }

    public string IsActive { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
