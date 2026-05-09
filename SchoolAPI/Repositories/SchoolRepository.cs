using Microsoft.EntityFrameworkCore;
using SchoolAPI.Models;

namespace SchoolAPI.Repositories
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly SchoolDbContext _context;

        public SchoolRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<School>> GetAllAsync() => await _context.Schools.ToListAsync();

        public async Task<School> GetByIdAsync(int id) => await _context.Schools.FindAsync(id);

        public async Task AddAsync(School school)
        {
            _context.Schools.Add(school);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(School school)
        {
            _context.Entry(school).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school != null)
            {
                _context.Schools.Remove(school);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id) => await _context.Schools.AnyAsync(e => e.Id == id);
    }
}