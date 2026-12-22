using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface IUserRepository : IRepository<AppUser>
    {
        Task<AppUser?> AuthenticateAsync(string userName, string password);
        Task<AppUser?> GetByUserNameAsync(string userName);
        Task<IEnumerable<AppUser>> GetTeachersAsync();
        Task<IEnumerable<AppUser>> GetStudentsAsync();
    }

    public class UserRepository : GenericRepository<AppUser>, IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;

        public UserRepository(AppDbContext context, UserManager<AppUser> userManager) : base(context)
        {
            _userManager = userManager;
        }

        public async Task<AppUser?> AuthenticateAsync(string userName, string password)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user != null && await _userManager.CheckPasswordAsync(user, password))
            {
                return user;
            }
            return null;
        }

        public async Task<AppUser?> GetByUserNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<IEnumerable<AppUser>> GetTeachersAsync()
        {
            return await _dbSet.Where(u => u.Role == UserRole.Ogretmen || u.Role == UserRole.Admin).ToListAsync();
        }

        public async Task<IEnumerable<AppUser>> GetStudentsAsync()
        {
            return await _dbSet.Where(u => u.Role == UserRole.Ogrenci).ToListAsync();
        }
    }
}
