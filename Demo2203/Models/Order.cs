using System;
using System.Collections.Generic;

namespace Demo2203.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public int? PvzId { get; set; }

    public int? UserId { get; set; }

    public int? CodePoluchenia { get; set; }

    public int? StatusId { get; set; }

    public virtual ICollection<OrderSostav> OrderSostavs { get; set; } = new List<OrderSostav>();

    public virtual Pvz? Pvz { get; set; }

    public virtual OrderStatus? Status { get; set; }

    public virtual User? User { get; set; }
}
