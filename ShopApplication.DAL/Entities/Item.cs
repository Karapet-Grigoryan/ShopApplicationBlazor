using System;
using System.Collections.Generic;

namespace ShopApplication.DAL.Entities;

public partial class Item
{
    public string ItemCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ItemType { get; set; } = null!;

    public decimal Cost { get; set; }

    public decimal Price { get; set; }

    public bool Taxable { get; set; }

    public int Quantity { get; set; }

    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; set; } = new List<SalesOrderDetail>();
}
