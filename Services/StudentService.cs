using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Student?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<Student> CreateAsync(Student student)
        {
            await _repo.AddAsync(student);
            await _repo.SaveAsync();
            return student;
        }

        public async Task<bool> UpdateAsync(int id, Student student)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            existing.Course = student.Course;

            _repo.Update(existing);
            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null) return false;

            _repo.Delete(student);
            await _repo.SaveAsync();
            return true;
        }
    }
}
