using System;
using System.Collections.Generic;

namespace kursovaya_SMPP.Models;

public partial class Specification
{
    public int IdSpecification { get; set; }

    public int IdProduct { get; set; }

    public string SpecificationName { get; set; } = null!;

    public string SpecificationValue { get; set; } = null!;

    public virtual Product IdProductNavigation { get; set; } = null!;
}
