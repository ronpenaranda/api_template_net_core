using WebApplication3.Interface;
using WebApplication3.Models;

namespace WebApplication3.Repositories
{
    public class UsersRepository : IUserRepository
    {
        public async Task<List<UserModel>> GetUsersAsync()
        {
            await Task.Delay(10);

            return new List<UserModel> { 
            new UserModel() { Username = "admin", Password = "123" },
            new UserModel() { Username = "john", Password = "456" },
            new UserModel() { Username = "user", Password = "456" }
        };
        }
    }
}
