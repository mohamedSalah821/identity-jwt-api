using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WepApi_Lab.Validators;

namespace WepApi_Lab.Models
{
    public class Student
    {
        [Key]
        public int SSN { get; set; }

        [Required(ErrorMessage ="Name is required.")]
        [MinLength(6, ErrorMessage = "Name must be at least 6 characters long.")]
        [MaxLength(15, ErrorMessage = "Name cannot exceed 15 characters.")]
        public string Name { get; set; }

        [Range(18, 22, ErrorMessage = "Age must be between 18 and 22.")]
        public int Age { get; set; }
        public string? Address { get; set; }

        [RegularExpression(@"^.*\.(png|jpg|jpeg|PNG|JPG|JPEG)$",
                ErrorMessage = "Only .png, .jpg, and .jpeg files are allowed.")]
        public string? ImageUrl { get; set; }

        [DataType(DataType.Date)]
        [DateOfBirth]
        public DateTime DateOfBirth { get; set; }

        /**********************************************************/
        public int? DepartmentNumber { get; set; }
        
        public Department Department { get; set; }
        /**********************************************************/

    }
}
