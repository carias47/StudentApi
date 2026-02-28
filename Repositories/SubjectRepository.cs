using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;

        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubjectsDto>> GetAllAsync()
        {
            return await _context.Subjects
                .AsNoTracking()
                .Select(s => new SubjectsDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Credits = s.Credits
                })
                .ToListAsync();
        }

        public async Task<List<Subject>> GetByIdsAsync(List<int> ids)
        {
            return await _context.Subjects
                .Where(s => ids.Contains(s.Id))
                .ToListAsync();
        }
    }
}
