using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Stock
{
    public int IdStock { get; set; }

    public int IdProduct { get; set; }

    public int IdWarehouse { get; set; }

    public int? Quantity { get; set; }

    public virtual Product IdProductNavigation { get; set; } = null!;

    public virtual Warehouse IdWarehouseNavigation { get; set; } = null!;
}
