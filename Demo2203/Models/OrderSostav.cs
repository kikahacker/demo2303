using System;
using System.Collections.Generic;

namespace Demo2203.Models;

public partial class OrderSostav
{
    public int OrderSostavId { get; set; }

    public int? OrderId { get; set; }

    public string? ProductArticle { get; set; }

    public int? Quantity { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? ProductArticleNavigation { get; set; }
}
