namespace WepApi_Lab.DTOs.Department
{
    public class DepartmentReadDto
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int StudentsCount { get; set; }

        public List<string>? StudentsNames { get; set; }

        public List<StudentInDepartmentDto>? Students { get; set; }

    }
}
