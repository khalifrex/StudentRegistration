using Microsoft.EntityFrameworkCore;
using StudentRegistration.API.Data;
using StudentRegistration.API.Models;

namespace StudentRegistration.API.Services
{
    public class StudentService
    {
        private readonly StudentRegistrationContext _context;

        public StudentService(StudentRegistrationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Department)
                .ToListAsync();
        }

        public IEnumerable<Student> GetAll()
        {
            return _context.Students
                .Include(s => s.Department)
                .ToList();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public Student? GetById(int id)
        {
            return _context.Students
                .Include(s => s.Department)
                .FirstOrDefault(s => s.Id == id);
        }

        public async Task<IEnumerable<Student>> GetByDepartmentAsync(int departmentId)
        {
            return await _context.Students
                .Include(s => s.Department)
                .Where(s => s.DepartmentId == departmentId)
                .ToListAsync();
        }

        public IEnumerable<Student> GetByDepartment(int departmentId)
        {
            return _context.Students
                .Include(s => s.Department)
                .Where(s => s.DepartmentId == departmentId)
                .ToList();
        }

        public async Task<IEnumerable<Student>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Students
                .Include(s => s.Department)
                .Where(s => s.FirstName.Contains(searchTerm) ||
                           s.LastName.Contains(searchTerm) ||
                           s.StudentId.Contains(searchTerm) ||
                           s.Email.Contains(searchTerm))
                .ToListAsync();
        }

        public IEnumerable<Student> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return _context.Students
                .Include(s => s.Department)
                .Where(s => s.FirstName.Contains(searchTerm) ||
                           s.LastName.Contains(searchTerm) ||
                           s.StudentId.Contains(searchTerm) ||
                           s.Email.Contains(searchTerm))
                .ToList();
        }

        public async Task<bool> AddAsync(Student student)
        {
            student.CreatedAt = DateTime.Now;
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return true;
        }

        public bool Add(Student student)
        {
            student.CreatedAt = DateTime.Now;
            _context.Students.Add(student);
            _context.SaveChanges();
            return true;
        }

        public async Task<bool> UpdateAsync(int id, Student updatedStudent)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return false;

            student.StudentId = updatedStudent.StudentId;
            student.FirstName = updatedStudent.FirstName;
            student.LastName = updatedStudent.LastName;
            student.Email = updatedStudent.Email;
            student.PhoneNumber = updatedStudent.PhoneNumber;
            student.DateOfBirth = updatedStudent.DateOfBirth;
            student.Status = updatedStudent.Status;
            student.DepartmentId = updatedStudent.DepartmentId;

            await _context.SaveChangesAsync();
            return true;
        }

        public bool Update(int id, Student updatedStudent)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;

            student.StudentId = updatedStudent.StudentId;
            student.FirstName = updatedStudent.FirstName;
            student.LastName = updatedStudent.LastName;
            student.Email = updatedStudent.Email;
            student.PhoneNumber = updatedStudent.PhoneNumber;
            student.DateOfBirth = updatedStudent.DateOfBirth;
            student.Status = updatedStudent.Status;
            student.DepartmentId = updatedStudent.DepartmentId;

            _context.SaveChanges();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

        public bool Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;

            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int id, string newStatus)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return false;

            student.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public bool UpdateStatus(int id, string newStatus)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;

            student.Status = newStatus;
            _context.SaveChanges();
            return true;
        }

        public async Task<bool> StudentIdExistsAsync(string studentId, int? excludeId = null)
        {
            return await _context.Students
                .AnyAsync(s => s.StudentId == studentId && 
                              (excludeId == null || s.Id != excludeId));
        }

        public bool StudentIdExists(string studentId, int? excludeId = null)
        {
            return _context.Students
                .Any(s => s.StudentId == studentId && 
                         (excludeId == null || s.Id != excludeId));
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Students
                .AnyAsync(s => s.Email == email && 
                              (excludeId == null || s.Id != excludeId));
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _context.Students
                .Any(s => s.Email == email && 
                         (excludeId == null || s.Id != excludeId));
        }

        public async Task<bool> HasStudentsInDepartmentAsync(int departmentId)
        {
            return await _context.Students.AnyAsync(s => s.DepartmentId == departmentId);
        }

        public bool HasStudentsInDepartment(int departmentId)
        {
            return _context.Students.Any(s => s.DepartmentId == departmentId);
        }
    }
}