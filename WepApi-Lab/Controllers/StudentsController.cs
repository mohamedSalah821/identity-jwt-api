using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi_Lab.Context;
using WepApi_Lab.DTOs.Student;
using WepApi_Lab.Models;

namespace WepApi_Lab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        /****************************************************************/
        private readonly AppDbContext _dbContext;

        public StudentsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        /****************************************************************/

        [HttpGet]
        public ActionResult<List<StudentReadDto>> GetAllStudent()
        {
            var allStds = _dbContext.Students.Include(s => s.Department).ToList();

            List<StudentReadDto> allStudentDtos = new List<StudentReadDto>();

            foreach (var std in allStds)
            {
                StudentReadDto allStudentDto = new StudentReadDto()
                {
                    SSN = std.SSN,
                    Name = std.Name,
                    Age = std.Age,
                    Address = std.Address,
                    ImageUrl = std.ImageUrl,
                    DateOfBirth = std.DateOfBirth,
                    DepartmentNumber = std.DepartmentNumber,
                    DepartmentName = std.Department?.Name
                };
                allStudentDtos.Add(allStudentDto);

            }

                return Ok(allStudentDtos);
            
        }

        [HttpGet("{id:int}")]
        public ActionResult<StudentReadDto> GetStudentById(int id)
        {
            var std = _dbContext.Students.Include(s => s.Department)
                        .FirstOrDefault(s=>s.SSN == id);
            if(std == null)
            {
                return NotFound(new { Message = $"The student with id = {id} not found !!!" });
            }
            StudentReadDto stdDto = new StudentReadDto()
            {
                SSN = std.SSN,
                Name = std.Name,
                Age = std.Age,
                Address = std.Address,
                ImageUrl = std.ImageUrl,
                DateOfBirth = std.DateOfBirth,
                DepartmentNumber = std.DepartmentNumber,
                DepartmentName = std.Department?.Name
            };
            return Ok(stdDto);
        }

        [HttpGet("{name:alpha}")]
        public ActionResult<StudentReadDto> GetStudentByName(string name)
        {
            var std = _dbContext.Students.Include(s => s.Department)
                .FirstOrDefault(s => s.Name == name);
            if (std== null)
            {
                return NotFound(new { Message = $"The student with Name = {name} not found !!!" });
            }

            StudentReadDto stdDto = new StudentReadDto()
            {
                SSN = std.SSN,
                Name = std.Name,
                Age = std.Age,
                Address = std.Address,
                ImageUrl = std.ImageUrl,
                DateOfBirth = std.DateOfBirth,
                DepartmentNumber = std.DepartmentNumber,
                DepartmentName = std.Department?.Name
            };

            return Ok(stdDto);
        }


        [HttpPost]
        public ActionResult<StudentReadDto> CreateStudent(StudentCreateDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(new {Message = "Somthing wrong"});

            }

            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                ImageUrl = dto.ImageUrl,
                DateOfBirth = dto.DateOfBirth,
                DepartmentNumber = dto.DepartmentNumber
            };
            _dbContext.Students.Add(student);
            _dbContext.SaveChanges();

            var result = new StudentReadDto
            {
                SSN = student.SSN,
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                ImageUrl = student.ImageUrl,
                DateOfBirth = student.DateOfBirth,
                DepartmentNumber = student.DepartmentNumber,
                
            };


            return CreatedAtAction("GetStudentById", new { id = student.SSN }, result);
        }

        [HttpPut("{id:int}")]
        public ActionResult<StudentReadDto> UpdateStudent([FromRoute] int id , StudentUpdateDto dto)
        {
            if (dto is null)
            {
                return BadRequest();
            }


            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var stdToUpdate = _dbContext.Students.Include(s=>s.Department).FirstOrDefault(e => e.SSN == id);
            if (stdToUpdate == null)
            {
                return BadRequest(new { Message = "Somthing wrong" });
            }

            stdToUpdate.Name = dto.Name;
            stdToUpdate.Age = dto.Age;
            stdToUpdate.Address = dto.Address;
            stdToUpdate.ImageUrl = dto.ImageUrl;
            stdToUpdate.DateOfBirth = dto.DateOfBirth;
            stdToUpdate.DepartmentNumber = dto.DepartmentNumber;

            var result = new StudentReadDto
            {
                SSN = stdToUpdate.SSN,
                Name = stdToUpdate.Name,
                Age = stdToUpdate.Age,
                Address = stdToUpdate.Address,
                ImageUrl = stdToUpdate.ImageUrl,
                DateOfBirth = stdToUpdate.DateOfBirth,
                DepartmentNumber = stdToUpdate.DepartmentNumber,
                DepartmentName = stdToUpdate.Department?.Name

            };

            _dbContext.SaveChanges();
            return Ok(result);

        }


        [HttpDelete("{id:int}")]
        public ActionResult<Student> Delete([FromRoute] int id)
        {
            var stdToDeleted = _dbContext.Students.FirstOrDefault(s => s.SSN == id);
            if (stdToDeleted == null)
            {
                
                return NotFound();
            }

            _dbContext.Remove(stdToDeleted);
            _dbContext.SaveChanges();
            return Ok(stdToDeleted);
        }

    }
}
