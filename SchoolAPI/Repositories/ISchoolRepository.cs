using SchoolAPI.Models;

namespace SchoolAPI.Repositories
{
    public interface ISchoolRepository
    {
        Task<IEnumerable<School>> GetAllAsync();
        Task<School> GetByIdAsync(int id);
        Task AddAsync(School school);
        Task UpdateAsync(School school);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}