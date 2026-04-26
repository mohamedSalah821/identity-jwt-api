using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WepApi_Lab.Models;
using WepApi_Lab.Models.Auth;

namespace WepApi_Lab.Context
{
    public class AppDbContext:IdentityDbContext<ApplicationUser,ApplicationRole,string>
    {
        public AppDbContext(){}
        public AppDbContext(DbContextOptions options):base(options){}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Seeding data for student
            var _departments = new List<Department>()
            {
                new Department { Number = 1, Name = "Computer Science", Location = "Building A" },
                new Department { Number = 2, Name = "Information Systems", Location = "Building B" },
                new Department { Number = 3, Name = "Artificial Intelligence", Location = "Building C" }
            };

            var _students = new List<Student>()
            {
                new Student { SSN = 1, Name = "Mohamed", DateOfBirth = new DateTime(2004, 5, 10), Age = 21, Address = "Cairo - Nasr City", ImageUrl = "https://example.com/images/student1.jpg", DepartmentNumber = 1 },
                new Student { SSN = 2, Name = "Ahmed", DateOfBirth = new DateTime(2003, 8, 15), Age = 22, Address = "Giza - Haram", ImageUrl = "https://example.com/images/student2.jpg", DepartmentNumber = 1 },
                new Student { SSN = 3, Name = "Mahmoud", DateOfBirth = new DateTime(2005, 3, 20), Age = 20, Address = "Alexandria - Smouha", ImageUrl = "https://example.com/images/student3.jpg", DepartmentNumber = 2 },
                new Student { SSN = 4, Name = "Abdullah", DateOfBirth = new DateTime(2004, 1, 1), Age = 22, Address = "Mansoura - Gehan Street", ImageUrl = "https://example.com/images/student4.jpg", DepartmentNumber = 2 },
                new Student { SSN = 5, Name = "Yasser", DateOfBirth = new DateTime(2006, 6, 1), Age = 19, Address = "Assiut - University Area", ImageUrl = "https://example.com/images/student5.jpg", DepartmentNumber = 3 },
                new Student { SSN = 6, Name = "Omar", DateOfBirth = new DateTime(2003, 9, 25), Age = 22, Address = "Tanta - Stadium", ImageUrl = "https://example.com/images/student6.jpg", DepartmentNumber = 3 }
            };

            modelBuilder.Entity<Student>().HasData(_students);
            modelBuilder.Entity<Department>().HasData(_departments);

            #endregion

            modelBuilder.Entity<Student>()
                .HasKey(s => s.SSN);

            base.OnModelCreating(modelBuilder);
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
