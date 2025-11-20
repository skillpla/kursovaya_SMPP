using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Product
{
    public int IdProduct { get; set; }

    public string NameProduct { get; set; } = null!;

    public int IdTypeProduct { get; set; }

    public virtual TypesProduct IdTypeProductNavigation { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Specification> Specifications { get; set; } = new List<Specification>();

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
