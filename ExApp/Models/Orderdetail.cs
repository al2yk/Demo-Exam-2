using System;
using System.Collections.Generic;

namespace ExApp.Models;

public partial class Orderdetail
{
    public int Id { get; set; }

    public int? ArticleId { get; set; }

    public int? Count { get; set; }

    public int? OrderId { get; set; }

    public virtual Product? Article { get; set; }

    public virtual Order? Order { get; set; }
}
