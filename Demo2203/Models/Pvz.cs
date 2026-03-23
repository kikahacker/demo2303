using System;
using System.Collections.Generic;

namespace Demo2203.Models;

public partial class Pvz
{
    public int PvzId { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
