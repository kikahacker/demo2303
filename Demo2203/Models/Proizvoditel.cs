using System;
using System.Collections.Generic;

namespace Demo2203.Models;

public partial class Proizvoditel
{
    public int ProizvoditelId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
