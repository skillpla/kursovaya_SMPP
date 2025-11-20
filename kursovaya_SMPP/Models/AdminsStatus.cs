using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class AdminsStatus
{
    public int IdStatus { get; set; }

    public int IdAdminStatus { get; set; }

    public string Status { get; set; } = null!;

    public DateTime LastActivity { get; set; }

    public virtual Admin IdAdminStatusNavigation { get; set; } = null!;
}
