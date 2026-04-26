using WepApi_Lab.Validators;

namespace WepApi_Lab.DTOs.Department
{
    public class DepartmentCreateDto
    {
        [Unique]
        public string Name { get; set; }
        public string Location { get; set; }
    }
}
