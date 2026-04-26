using System.ComponentModel.DataAnnotations;
using WepApi_Lab.Context;
using WepApi_Lab.Models;

namespace WepApi_Lab.Validators
{
    public class UniqueAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var context = validationContext.GetService<AppDbContext>();
            if (context == null)
                return ValidationResult.Success;
            if (value ==null)
                return ValidationResult.Success;


            var name = value?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return ValidationResult.Success;

            var dept = validationContext.ObjectInstance as Department;

            int currentId =dept?.Number ?? 0;

            var exists = context.Departments.
                  Any(d => d.Name.ToLower() == name.ToLower()
                  && d.Number != currentId);

            if (exists)
            {
                return new ValidationResult("Department Name must be unique");
            }

            return ValidationResult.Success;
        }
    }
}
