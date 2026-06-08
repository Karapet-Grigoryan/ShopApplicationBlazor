using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ShopApplication.BLL.Enums;

namespace ShopApplication.BLL.DTOs
{
    public class ItemDto : IValidatableObject
    {
        [Required(ErrorMessage = "ItemCode is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters")]
        public required string ItemCode { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Maximum 200 characters")]
        public required string Description { get; set; }

        [Required(ErrorMessage = "ItemType is required.")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters")]
        public required string ItemType { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Cost must be non-negative.")]
        public required decimal Cost { get; set; }

       // [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        [Range(typeof(decimal), "0.0001", "79228162514264337593543950335", ErrorMessage = "Price must be greater than zero.")]
        public required decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative.")]
        public required int Quantity { get; set; }

        public bool Taxable { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Price <= Cost)
            {
                yield return new ValidationResult("Price must be greater than Cost.",[nameof(Price), nameof(Cost)]);
            }
        }
    }
}
