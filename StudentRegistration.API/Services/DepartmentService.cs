using Microsoft.EntityFrameworkCore;
using StudentRegistration.API.Data;
using StudentRegistration.API.Models;

namespace StudentRegistration.API.Services
{
    public class DepartmentService
    {
        private readonly StudentRegistrationContext _context;

        public DepartmentService(StudentRegistrationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public IEnumerable<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public Department? GetById(int id)
        {
            return _context.Departments.Find(id);
        }

        public async Task<Department?> GetByNameAsync(string name)
        {
            return await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentName == name);
        }

        public Department? GetByName(string name)
        {
            return _context.Departments
                .FirstOrDefault(d => d.DepartmentName == name);
        }

        public async Task<bool> DepartmentExistsAsync(int id)
        {
            return await _context.Departments.AnyAsync(d => d.Id == id);
        }

        public bool DepartmentExists(int id)
        {
            return _context.Departments.Any(d => d.Id == id);
        }

        public async Task AddAsync(Department department)
        {
            department.CreatedAt = DateTime.Now;
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        public void Add(Department department)
        {
            department.CreatedAt = DateTime.Now;
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public async Task<bool> UpdateAsync(int id, Department updatedDepartment)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return false;

            department.DepartmentName = updatedDepartment.DepartmentName;
            department.Description = updatedDepartment.Description;

            await _context.SaveChangesAsync();
            return true;
        }

        public bool Update(int id, Department updatedDepartment)
        {
            var department = _context.Departments.Find(id);
            if (department == null) return false;

            department.DepartmentName = updatedDepartment.DepartmentName;
            department.Description = updatedDepartment.Description;

            _context.SaveChanges();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }

        public bool Delete(int id)
        {
            var department = _context.Departments.Find(id);
            if (department == null) return false;

            _context.Departments.Remove(department);
            _context.SaveChanges();
            return true;
        }

        public int GetStudentCount(int departmentId, IEnumerable<Student> students)
        {
            return _context.Students.Count(s => s.DepartmentId == departmentId);
        }
    }
}