using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ShopApplication.BLL.DTOs
{
    public class DailyTotalsDto
    {
        public required string ItemCode { get; set; }
        public required string Description { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxTotalAmount { get; set; }
    }
}
