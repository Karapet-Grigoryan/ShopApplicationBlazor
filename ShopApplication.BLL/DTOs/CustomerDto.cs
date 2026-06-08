using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ShopApplication.BLL.Enums;

namespace ShopApplication.BLL.DTOs
{
    public class CustomerDto : IValidatableObject
    {
        [Required(ErrorMessage = "CustomerCode is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        public required string CustomerCode { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters.")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "LastName is required.")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters.")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Maximum 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Phone is required.")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        [Phone(ErrorMessage = "Invalid phone format.")]
        public required string Phone { get; set; }

        [Required(ErrorMessage = "DateOfBirth is required.")]
        public required DateOnly DateOfBirth { get; set; }

        public CustomerStatus Status { get; set; } = CustomerStatus.Active;

        //[StringLength(20, ErrorMessage = "Maximum 20 characters.")]
        //public string? Status { get; set; } = "Active";

        public DateOnly? CreatedAt { get; set; } // = DateOnly.FromDateTime(DateTime.Today);

        public DateOnly? UpdatedAt { get; set; } // = DateOnly.FromDateTime(DateTime.Today);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            //var allowedStatuses = new[] { "Active", "Inactive", "Suspended" };
            //if (Status != null && !allowedStatuses.Contains(Status))
            //{
            //    yield return new ValidationResult("Status must be 'Active', 'Inactive', or 'Suspended'.", [nameof(Status)]);
            //}

            if (DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult("DateOfBirth must be in the past.", [nameof(DateOfBirth)]);
            }
        }
    }
}
