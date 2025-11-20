using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class OrdersHistory
{
    public int IdOrderHis { get; set; }

    public int IdOrderOrder { get; set; }

    public int AdminHistory { get; set; }

    public virtual Admin AdminHistoryNavigation { get; set; } = null!;

    public virtual Order IdOrderOrderNavigation { get; set; } = null!;
}
