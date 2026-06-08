using ShopApplication.BLL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace ShopApplication.BLL.DTOs
{
    public class SalesOrderDto // : IValidatableObject
    {
        [Required(ErrorMessage = "OrderNbr is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        public required string OrderNbr { get; set; }

        [Required(ErrorMessage = "CustomerCode is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        public required string CustomerCode { get; set; }

        public DateOnly OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [StringLength(400, ErrorMessage = "Maximum 400 characters.")]
        public string? Address { get; set; }

        //[Range(0.0001, double.MaxValue, ErrorMessage = "TotalAmount must be greater than zero.")]
        //[Range(typeof(decimal), "0.0001", "79228162514264337593543950335", ErrorMessage = "Total Amount must be greater than zero.")]
        public decimal Subtotal { get; set; } 

        //[Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "The Total Tax Amount must be greater than or equal to zero.")]
        public decimal TaxTotal { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        //[StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        //public string? OrderStatus { get; set; } = "Pending";

        //[StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        //public string? PaymentStatus { get; set; } = "Unpaid";

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    var allowedOrderStatuses = new[] { "Pending", "Shipped", "Delivered" };
        //    if (OrderStatus != null && !allowedOrderStatuses.Contains(OrderStatus))
        //        yield return new ValidationResult("OrderStatus must be 'Pending', 'Shipped', or 'Delivered'.", [nameof(OrderStatus)]);

        //    var allowedPaymentStatuses = new[] { "Unpaid", "Paid", "Failed", "Refunded" };
        //    if (PaymentStatus != null && !allowedPaymentStatuses.Contains(PaymentStatus))
        //        yield return new ValidationResult("PaymentStatus must be 'Unpaid', 'Paid', 'Failed', or 'Refunded'.", [nameof(PaymentStatus)]);
        //}
    }
}
