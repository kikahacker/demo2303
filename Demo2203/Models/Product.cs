using System;
using System.Collections.Generic;

namespace Demo2203.Models;

public partial class Product
{
    public string Article { get; set; } = null!;

    public string? Name { get; set; }

    public int? UnitId { get; set; }

    public double? Price { get; set; }

    public int? MaxDiscount { get; set; }

    public int? ProizvoditelId { get; set; }

    public int? PostavshikId { get; set; }

    public int? CategoryId { get; set; }

    public int? CurrentDiscount { get; set; }

    public int? QuantityInStorage { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderSostav> OrderSostavs { get; set; } = new List<OrderSostav>();

    public virtual Postavshik? Postavshik { get; set; }

    public virtual Proizvoditel? Proizvoditel { get; set; }

    public virtual Unit? Unit { get; set; }
}
