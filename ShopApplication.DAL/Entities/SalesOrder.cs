using System;
using System.Collections.Generic;

namespace ShopApplication.DAL.Entities;

public partial class SalesOrder
{
    public string OrderNbr { get; set; } = null!;

    public string CustomerCode { get; set; } = null!;

    public DateOnly OrderDate { get; set; }

    public string? Address { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxTotal { get; set; }

    public string? OrderStatus { get; set; }

    public string? PaymentStatus { get; set; }

    public virtual Customer CustomerCodeNavigation { get; set; } = null!;

    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; set; } = new List<SalesOrderDetail>();
}
