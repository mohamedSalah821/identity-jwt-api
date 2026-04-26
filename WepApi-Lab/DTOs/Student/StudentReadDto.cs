using System.ComponentModel.DataAnnotations;
using WepApi_Lab.Models;
using WepApi_Lab.Validators;

namespace WepApi_Lab.DTOs.Student
{
    public class StudentReadDto
    {
       
        public int SSN { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }
        public string? Address { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime DateOfBirth { get; set; }

        /**********************************************************/
        public int? DepartmentNumber { get; set; }
        public string? DepartmentName { get; set; }

        /**********************************************************/

    }
}
