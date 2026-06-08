using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ShopApplication.BLL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace ShopApplication.PL.Models
{
    public class SalesOrderUpsertVm : IValidatableObject
    {
        public SalesOrderDto Order { get; set; } = new() 
        {
            OrderNbr = string.Empty,
            CustomerCode = string.Empty
        };
        public List<SalesOrderDetailDto> OrderLines { get; set; } = [];

        [ValidateNever]
        public List<SalesOrderDetailDto> TaxLines
        {
            get
            {
                return [.. OrderLines.Where(l => l.Taxable)];
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (OrderLines == null || OrderLines.Count == 0)
            {
                yield return new ValidationResult("Order must have at least one line.", [nameof(OrderLines)]);
            }
        }
    }
}
