using System.ComponentModel.DataAnnotations;
using WepApi_Lab.Models;

namespace WepApi_Lab.Validators
{


    public class DateOfBirthAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime dateOfBirth)
                return new ValidationResult("Invalid Date");

            if (dateOfBirth > DateTime.Now)
                return new ValidationResult("Date cannot be in future");

            var age = DateTime.Today.Year - dateOfBirth.Year;

            if (age < 18 || age > 22)
                return new ValidationResult("Age must be between 18 and 22");

            return ValidationResult.Success;
        }
    }
}