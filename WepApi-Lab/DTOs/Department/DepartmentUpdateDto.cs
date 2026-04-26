using WepApi_Lab.Validators;

namespace WepApi_Lab.DTOs.Department
{
    public class DepartmentUpdateDto
    {
        [Unique]
        public string Name { get; set; }
        public string Location { get; set; }
    }
}
