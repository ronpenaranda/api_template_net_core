using WebApplication3.Interface;
using WebApplication3.Models;

namespace WebApplication3.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Login(string username, string password)
        {
            var users = await _repo.GetUsersAsync();
            return users.Any(u => u.Username == username && u.Password == password);
        }
        public async Task<List<UserModel>> GetUsers()
        {
            return await _repo.GetUsersAsync();
        }
    }
}


