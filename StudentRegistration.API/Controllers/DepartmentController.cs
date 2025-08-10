using StudentRegistration.API.Models;
using StudentRegistration.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace StudentRegistration.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _departmentService;
        private readonly StudentService _studentService;

        public DepartmentController(DepartmentService departmentService, StudentService studentService)
        {
            _departmentService = departmentService;
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var departments = _departmentService.GetAll().Select(d => new
            {
                d.Id,
                d.DepartmentName,
                d.Description,
                d.CreatedAt,
                StudentCount = _departmentService.GetStudentCount(d.Id, _studentService.GetAll())
            });
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var department = _departmentService.GetById(id);
            if (department == null)
                return NotFound($"Department not found with id {id}");

            var result = new
            {
                department.Id,
                department.DepartmentName,
                department.Description,
                department.CreatedAt,
                StudentCount = _departmentService.GetStudentCount(department.Id, _studentService.GetAll())
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudents(int id)
        {
            var department = _departmentService.GetById(id);
            if (department == null)
                return NotFound($"Department not found with id {id}");

            var students = _studentService.GetByDepartment(id);
            return Ok(students);
        }

        [HttpPost]
        public IActionResult Post(Department model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid department data");

            // Check if department name already exists
            if (_departmentService.GetByName(model.DepartmentName) != null)
                return BadRequest($"Department with name '{model.DepartmentName}' already exists");

            _departmentService.Add(model);
            return Ok("Department created successfully");
        }

        [HttpPut]
        public IActionResult Put(Department model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Department Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid department data");

            var existingDepartment = _departmentService.GetById(model.Id);
            if (existingDepartment == null)
                return NotFound($"Department not found with id {model.Id}");

            // Check if new name conflicts with existing department (excluding current)
            var departmentWithSameName = _departmentService.GetByName(model.DepartmentName);
            if (departmentWithSameName != null && departmentWithSameName.Id != model.Id)
                return BadRequest($"Department with name '{model.DepartmentName}' already exists");

            var updated = _departmentService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Department not found with id {model.Id}");

            return Ok("Department updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var department = _departmentService.GetById(id);
            if (department == null)
                return NotFound($"Department not found with id {id}");

            // Check if department has students
            if (_studentService.HasStudentsInDepartment(id))
                return BadRequest("Cannot delete department with existing students. Please reassign or delete students first.");

            var deleted = _departmentService.Delete(id);
            if (!deleted)
                return NotFound($"Department not found with id {id}");

            return Ok("Department deleted successfully");
        }
    }
}