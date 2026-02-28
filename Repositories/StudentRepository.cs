using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<StudentResponseDto> Students, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, string? query)
        {
            var studentQuery = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var search = query.Trim().ToLower();
                studentQuery = studentQuery.Where(s =>
                    s.Name.Contains(search) ||
                    s.Surname.Contains(search));
            }

            var totalCount = await studentQuery.CountAsync();

            var students = await studentQuery
                .OrderBy(s => s.Surname)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Surname = s.Surname,
                    Subjects = s.StudentSubjects
                        .Select(x => new SubjectsDto
                        {
                            Id = x.SubjectId,
                            Name = x.Subject.Name,
                            Credits = x.Subject.Credits
                        })
                        .ToList()
                })
                .ToListAsync();

            return (students, totalCount);
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Students
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new StudentResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Surname = s.Surname,
                    Subjects = s.StudentSubjects
                        .Select(x => new SubjectsDto
                        {
                            Id = x.SubjectId,
                            Name = x.Subject.Name,
                            Credits = x.Subject.Credits
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ClassmateGroupDto>> GetClassmatesAsync(int studentId)
        {
            var exists = await _context.Students.AnyAsync(s => s.Id == studentId);
            if (!exists) throw new KeyNotFoundException("Estudiante no encontrado.");

            var subjectIds = await _context.StudentSubjects
                .Where(ss => ss.StudentId == studentId)
                .Select(ss => ss.SubjectId)
                .ToListAsync();

            var classmates = await _context.StudentSubjects
                .Where(ss => subjectIds.Contains(ss.SubjectId) && ss.StudentId != studentId)
                .Select(ss => new
                {
                    ss.SubjectId,
                    SubjectName = ss.Subject.Name,
                    StudentName = ss.Student.Name
                })
                .ToListAsync();

            return classmates
                .GroupBy(c => new { c.SubjectId, c.SubjectName })
                .Select(g => new ClassmateGroupDto
                {
                    SubjectId = g.Key.SubjectId,
                    SubjectName = g.Key.SubjectName,
                    ClassmateNames = g.Select(x => x.StudentName).Distinct().ToList()
                });
        }

        public async Task<bool> ExistsByNameAsync(string name, string surname, int? excludeId = null)
        {
            return await _context.Students.AnyAsync(s =>
                s.Name == name &&
                s.Surname == surname &&
                (excludeId == null || s.Id != excludeId));
        }

        public async Task<Student?> GetWithSubjectsAsync(int id)
        {
            return await _context.Students
                .Include(s => s.StudentSubjects)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student> AddAsync(Student student, List<StudentSubject> studentSubjects)
        {
            _context.Students.Add(student);
            await _context.StudentSubjects.AddRangeAsync(studentSubjects);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task UpdateAsync(Student student, IEnumerable<StudentSubject> newSubjects)
        {
            _context.StudentSubjects.RemoveRange(student.StudentSubjects);
            await _context.StudentSubjects.AddRangeAsync(newSubjects);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student student)
        {
            _context.StudentSubjects.RemoveRange(student.StudentSubjects);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
