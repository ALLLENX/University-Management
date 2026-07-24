using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.DTOs.Students;
using UniversityManagement.Models;

namespace UniversityManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly UniversityManagementContext _context;

        public StudentsController(UniversityManagementContext context)
        {
            _context = context;
        }

        //=========================================================
        // GET: api/students
        // GET: api/students?departmentId=1
        // GET: api/students?name=sahil
        // GET: api/students?departmentId=1&name=sahil
        //=========================================================

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetStudents(
            [FromQuery] int? departmentId,
            [FromQuery] string? name)
        {
            var query = _context.Students
                                .Include(s => s.Department)
                                .AsQueryable();

            // Filter by Department
            if (departmentId.HasValue)
            {
                query = query.Where(s => s.Departmentid == departmentId);
            }

            // Search by First Name or Last Name
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(s =>
                    (s.Firstname != null && s.Firstname.Contains(name)) ||
                    (s.Lastname != null && s.Lastname.Contains(name)));
            }

            var students = await query
                .Select(s => new StudentResponseDto
                {
                    StudentId = s.Studentid,
                    FirstName = s.Firstname,
                    LastName = s.Lastname,
                    Email = s.Email,
                    DepartmentId = s.Departmentid
                })
                .ToListAsync();

            return Ok(students);
        }

        //=========================================================
        // GET: api/students/5
        //=========================================================

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentResponseDto>> GetStudent(int id)
        {
            var student = await _context.Students
                                        .Include(s => s.Department)
                                        .FirstOrDefaultAsync(s => s.Studentid == id);

            if (student == null)
            {
                return NotFound(new
                {
                    Message = $"Student with Id {id} not found."
                });
            }

            var response = new StudentResponseDto
            {
                StudentId = student.Studentid,
                FirstName = student.Firstname,
                LastName = student.Lastname,
                Email = student.Email,
                DepartmentId = student.Departmentid
            };

            return Ok(response);
        }
    }
}