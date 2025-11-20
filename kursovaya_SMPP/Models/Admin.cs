using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Admin
{
    public int IdAdmin { get; set; }

    public string LoginAdmin { get; set; } = null!;

    public string PasswordAdmin { get; set; } = null!;

    public string FirstnameAdmin { get; set; } = null!;

    public string LastnameAdmin { get; set; } = null!;

    public string EmailAdmin { get; set; } = null!;

    public virtual AdminsStatus? AdminsStatus { get; set; }

    public virtual ICollection<OrdersHistory> OrdersHistories { get; set; } = new List<OrdersHistory>();
}
