using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Warehouse
{
    public int IdWarehouse { get; set; }

    public string NameWarehouse { get; set; } = null!;

    public string Address { get; set; } = null!;

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
