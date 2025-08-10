using StudentRegistration.API.Models;
using StudentRegistration.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace StudentRegistration.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;
        private readonly DepartmentService _departmentService;

        public StudentController(StudentService studentService, DepartmentService departmentService)
        {
            _studentService = studentService;
            _departmentService = departmentService;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_studentService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = _studentService.GetById(id);
            return student is null ? NotFound($"Student not found with id {id}") : Ok(student);
        }

        [HttpGet("{departmentId}")]
        public IActionResult GetByDepartment(int departmentId)
        {
            var department = _departmentService.GetById(departmentId);
            if (department == null)
                return NotFound($"Department not found with id {departmentId}");

            var students = _studentService.GetByDepartment(departmentId);
            return Ok(students);
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty");

            var students = _studentService.Search(searchTerm);
            return Ok(students);
        }

        [HttpPost]
        public IActionResult Post(Student model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid student data");

            // Validate department exists
            if (!_departmentService.DepartmentExists(model.DepartmentId))
                return BadRequest($"Department with id {model.DepartmentId} does not exist");

            // Check if student ID already exists
            if (_studentService.StudentIdExists(model.StudentId))
                return BadRequest($"Student with ID '{model.StudentId}' already exists");

            // Check if email already exists
            if (_studentService.EmailExists(model.Email))
                return BadRequest($"Student with email '{model.Email}' already exists");

            var added = _studentService.Add(model);
            if (!added)
                return BadRequest("Failed to create student");

            return Ok("Student created successfully");
        }

        [HttpPut]
        public IActionResult Put(Student model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Student Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid student data");

            var student = _studentService.GetById(model.Id);
            if (student == null)
                return NotFound($"Student not found with id {model.Id}");

            // Validate department exists
            if (!_departmentService.DepartmentExists(model.DepartmentId))
                return BadRequest($"Department with id {model.DepartmentId} does not exist");

            // Check if student ID conflicts with existing student (excluding current)
            if (_studentService.StudentIdExists(model.StudentId, model.Id))
                return BadRequest($"Student with ID '{model.StudentId}' already exists");

            // Check if email conflicts with existing student (excluding current)
            if (_studentService.EmailExists(model.Email, model.Id))
                return BadRequest($"Student with email '{model.Email}' already exists");

            var updated = _studentService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Student not found with id {model.Id}");

            return Ok("Student updated successfully");
        }

        [HttpPut("{id}/{status}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest("Status cannot be empty");

            var validStatuses = new[] { "Active", "Inactive", "Graduated", "Suspended" };
            if (!validStatuses.Contains(status))
                return BadRequest($"Invalid status. Valid statuses are: {string.Join(", ", validStatuses)}");

            var student = _studentService.GetById(id);
            if (student == null)
                return NotFound($"Student not found with id {id}");

            var updated = _studentService.UpdateStatus(id, status);
            if (!updated)
                return NotFound($"Student not found with id {id}");

            return Ok("Student status updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null)
                return NotFound($"Student not found with id {id}");

            var deleted = _studentService.Delete(id);
            if (!deleted)
                return NotFound($"Student not found with id {id}");

            return Ok("Student deleted successfully");
        }
    }
}