using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi_Lab.Context;
using WepApi_Lab.DTOs.Department;
using WepApi_Lab.Models;

namespace WepApi_Lab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<DepartmentReadDto>> GetAll()
        {
            var departments = _context.Departments
                .Include(d => d.Students)
                .Select(d => new DepartmentReadDto
                {
                    Number = d.Number,
                    Name = d.Name,
                    Location = d.Location,

                    StudentsCount = d.Students.Count(),

                    StudentsNames = d.Students
                        .Select(s => s.Name)
                        .ToList()
                })
                .ToList();

            return Ok(departments);
        }
        [HttpGet("{id:int}")]
        public ActionResult<DepartmentReadDto> GetDepartmentById(int id)
        {
            var deptarment = _context.Departments.Include(d => d.Students)
                .FirstOrDefault(d => d.Number == id);

            if (deptarment == null)
            {
                return NotFound();
            }
            var res = new DepartmentReadDto
            {
                Number = deptarment.Number,
                Name = deptarment.Name,
                Location = deptarment.Location,
                Students = deptarment.Students.Select(s => new StudentInDepartmentDto
                {
                    SSN = s.SSN,
                    Name = s.Name
                }).ToList()
            };
            return Ok(res);

        }

        [HttpPost]
        public ActionResult<DepartmentReadDto> CreateDepartment(DepartmentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var dept = new Department()
            {
                Name = dto.Name,
                Location = dto.Location
            };


            _context.Departments.Add(dept);
            _context.SaveChanges();

            var result = new DepartmentReadDto
            {
                Number = dept.Number,
                Name = dept.Name,
                Location = dept.Location
            };

            return CreatedAtAction(nameof(GetDepartmentById), new { id = dept.Number }, result);


        }


        [HttpPut("{id:int}")]
        public ActionResult UpdateDepartment(int id, DepartmentUpdateDto dto)
        {
            var dept = _context.Departments.FirstOrDefault(d => d.Number == id);

            if (dept == null)
                return NotFound();

            dept.Name = dto.Name;
            dept.Location = dto.Location;

            _context.SaveChanges();

            return Ok();

        }



        [HttpDelete("{id:int}")]
        public ActionResult DeleteDepartment(int id)
        {
            var dept = _context.Departments.FirstOrDefault(d => d.Number == id);

            if (dept == null)
                return NotFound();

            _context.Departments.Remove(dept);
            _context.SaveChanges();

            return Ok();
        }

    }




    }
