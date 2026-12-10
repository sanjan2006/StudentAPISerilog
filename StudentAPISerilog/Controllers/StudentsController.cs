using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private static readonly List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "IT" },
            new Student { Id = 2, Name = "Priya", Department = "CSE" },
            new Student { Id = 3, Name = "Karthik", Department = "ECE" }
        };
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} was successfully retrieved",
                    student.Id);
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student with ID {StudentId}",
                    id);

                return StatusCode(
                    500,
                    "An unexpected error occurred");
            }
        }
    }
}
