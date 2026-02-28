using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public interface IStudentRepository
    {
        Task<(List<StudentResponseDto> Students, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, string? query);
        Task<StudentResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<ClassmateGroupDto>> GetClassmatesAsync(int studentId);
        Task<bool> ExistsByNameAsync(string name, string surname, int? excludeId = null);
        Task<Student?> GetWithSubjectsAsync(int id);
        Task<Student> AddAsync(Student student, List<StudentSubject> studentSubjects);
        Task UpdateAsync(Student student, IEnumerable<StudentSubject> newSubjects);
        Task DeleteAsync(Student student);
    }
}
