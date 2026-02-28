using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public interface ISubjectRepository
    {
        Task<IEnumerable<SubjectsDto>> GetAllAsync();
        Task<List<Subject>> GetByIdsAsync(List<int> ids);
    }
}
