using System;
using System.Collections.Generic;

namespace ExApp.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Article { get; set; }

    public int? TypeId { get; set; }

    public string? Unit { get; set; }

    public int? Cost { get; set; }

    public int? ProviderId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? Sale { get; set; }

    public int? QuantityInStock { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Manufacture? Manufacturer { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Provider? Provider { get; set; }

    public virtual Type? Type { get; set; }
}
