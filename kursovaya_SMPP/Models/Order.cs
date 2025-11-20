using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Order
{
    public int IdOrder { get; set; }

    public DateOnly DateStartOrder { get; set; }

    public DateOnly? DateEndOrder { get; set; }

    public string UserAdress { get; set; } = null!;

    public int IdProduct { get; set; }

    public int AmountProducts { get; set; }

    public string StatusOrder { get; set; } = null!;

    public int IdUser { get; set; }

    public virtual Product IdProductNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual OrdersHistory? OrdersHistory { get; set; }
}
