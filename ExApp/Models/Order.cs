using System;
using System.Collections.Generic;

namespace ExApp.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? OrderDelivery { get; set; }

    public int? PointId { get; set; }

    public int? UserId { get; set; }

    public int? Code { get; set; }

    public int? StatusId { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Point? Point { get; set; }

    public virtual Status? Status { get; set; }

    public virtual User? User { get; set; }
}
