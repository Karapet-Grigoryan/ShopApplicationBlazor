using System;
using System.Collections.Generic;

namespace ShopApplication.DAL.Entities;

public partial class SalesOrderDetail
{
    public int DetailId { get; set; }

    public string OrderNbr { get; set; } = null!;

    public string ItemCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal Amount { get; set; }

    public bool Taxable { get; set; }

    public decimal TaxRate { get; set; }

    public decimal TaxAmount { get; set; }

    public virtual Item ItemCodeNavigation { get; set; } = null!;

    public virtual SalesOrder OrderNbrNavigation { get; set; } = null!;
}
