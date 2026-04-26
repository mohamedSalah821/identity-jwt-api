using System.ComponentModel.DataAnnotations;
using WepApi_Lab.Validators;

namespace WepApi_Lab.Models
{
    public class Department
    {
        [Key]
        public int Number { get; set; }

        [Unique]
        public string Name { get; set; }
        public string Location { get; set; }

        /**********************************************************/
        public ICollection<Student> Students { get; set; } =
            new HashSet<Student>();
        /**********************************************************/
    }
}
