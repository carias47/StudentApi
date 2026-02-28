using Microsoft.Extensions.Options;
using StudentApi.Configuration;
using StudentApi.DTOs;
using StudentApi.Exceptions;
using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly int _requiredSubjects;

        public StudentService(
            IStudentRepository studentRepository,
            ISubjectRepository subjectRepository,
            IOptions<BusinessRulesConfig> businessRules)
        {
            _studentRepository = studentRepository;
            _subjectRepository = subjectRepository;
            _requiredSubjects = businessRules.Value.RequiredSubjects;
        }

        public async Task<PagedResultDto> GetAllAsync(int pageNumber, int pageSize, string? query)
        {
            var (students, totalCount) = await _studentRepository.GetPagedAsync(pageNumber, pageSize, query);
            return new PagedResultDto
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                query = query,
                Students = students
            };
        }

        public Task<StudentResponseDto?> GetByIdAsync(int id) =>
            _studentRepository.GetByIdAsync(id);

        public Task<IEnumerable<ClassmateGroupDto>> GetClassmatesAsync(int studentId) =>
            _studentRepository.GetClassmatesAsync(studentId);

        public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
        {
            var uniqueSubjectIds = dto.SubjectIds?.Distinct().ToList();
            if (uniqueSubjectIds == null || uniqueSubjectIds.Count != _requiredSubjects)
                throw new InvalidSubjectCountException(_requiredSubjects);

            var nameDto = dto.Name.Trim();
            var surnameDto = dto.Surname.Trim();

            if (await _studentRepository.ExistsByNameAsync(nameDto, surnameDto))
                throw new StudentAlreadyExistsException(nameDto, surnameDto);

            var subjects = await _subjectRepository.GetByIdsAsync(uniqueSubjectIds);
            if (subjects.Count != _requiredSubjects)
                throw new SubjectNotFoundException();

            if (subjects.Select(s => s.ProfessorId).Distinct().Count() != _requiredSubjects)
                throw new DuplicateProfessorException();

            var student = new Student { Name = nameDto, Surname = surnameDto };
            var studentSubjects = subjects.Select(s => new StudentSubject
            {
                Student = student,
                SubjectId = s.Id
            }).ToList();

            await _studentRepository.AddAsync(student, studentSubjects);

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Surname = student.Surname,
                Subjects = subjects.Select(s => new SubjectsDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Credits = s.Credits
                }).ToList()
            };
        }

        public async Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _studentRepository.GetWithSubjectsAsync(id);
            if (student == null) return null;

            var nameDto = dto.Name.Trim();
            var surnameDto = dto.Surname.Trim();

            if (await _studentRepository.ExistsByNameAsync(nameDto, surnameDto, excludeId: id))
                throw new StudentAlreadyExistsException(nameDto, surnameDto);

            var uniqueSubjectIds = dto.SubjectIds?.Distinct().ToList();
            if (uniqueSubjectIds == null || uniqueSubjectIds.Count != _requiredSubjects)
                throw new InvalidSubjectCountException(_requiredSubjects);

            var subjects = await _subjectRepository.GetByIdsAsync(uniqueSubjectIds);
            if (subjects.Count != _requiredSubjects)
                throw new SubjectNotFoundException();

            if (subjects.Select(s => s.ProfessorId).Distinct().Count() != _requiredSubjects)
                throw new DuplicateProfessorException();

            student.Name = nameDto;
            student.Surname = surnameDto;

            var newRelations = subjects.Select(s => new StudentSubject
            {
                StudentId = id,
                SubjectId = s.Id
            });

            await _studentRepository.UpdateAsync(student, newRelations);

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Surname = student.Surname,
                Subjects = subjects.Select(s => new SubjectsDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Credits = s.Credits
                }).ToList()
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _studentRepository.GetWithSubjectsAsync(id);
            if (student == null) return false;

            await _studentRepository.DeleteAsync(student);
            return true;
        }
    }
}
