using WebApplication3.Models;

namespace WebApplication3.Interface
{
    public interface IUserService
    {
        Task<bool> Login(string username, string password);
        Task<List<UserModel>> GetUsers();
    }
}
