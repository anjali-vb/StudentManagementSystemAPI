using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Repository;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        IStudentRepository studentRepository;

        public StudentsController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Student> students = studentRepository.GetAllStudents();
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Student student = studentRepository.GetStudentById(id);
            if (student == null)
                return NotFound($"Student with Id = {id} not found");
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult Add([FromBody] Student student)
        {
            try
            {
                studentRepository.AddStudent(student);
                return Ok("Student added successfully");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool isDeleted = studentRepository.DeleteStudent(id);
            if (isDeleted)
                return Ok($"Student with Id = {id} removed successfully");
            return NotFound($"Student with Id = {id} does not exist");
        }
    }
}

