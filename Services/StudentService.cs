using Students.Models;
using Students.Repositories;

namespace Students.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Student>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Student?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddAsync(Student student) => _repo.AddAsync(student);
        public Task UpdateAsync(Student student) => _repo.UpdateAsync(student);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}