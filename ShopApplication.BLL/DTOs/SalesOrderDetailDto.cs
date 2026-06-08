using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ShopApplication.BLL.DTOs
{
    public class SalesOrderDetailDto
    {
        public int DetailId { get; set; }

        [Required(ErrorMessage = "OrderNbr is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        public required string OrderNbr { get; set; }

        [Required(ErrorMessage = "ItemCode is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        public required string ItemCode { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Maximum 200 characters.")]
        public required string Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }

        // [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        [Range(typeof(decimal), "0.0001", "79228162514264337593543950335", ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        //[Range(0.0001, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        //[Range(typeof(decimal), "0.0001", "79228162514264337593543950335", ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        public bool Taxable { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Tax Rate must be greater than or equal to zero.")]
        public decimal TaxRate { get; set; }

        //[Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Tax Amount must be greater than or equal to zero.")]
        public decimal TaxAmount { get; set; }
    }
}
