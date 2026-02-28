using StudentApi.DTOs;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public Task<IEnumerable<SubjectsDto>> GetAllSubjectsAsync() =>
            _subjectRepository.GetAllAsync();
    }
}
