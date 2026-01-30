using WebApplication3.Models;

namespace WebApplication3.Interface
{
    public interface IUserRepository
    {
        Task<List<UserModel>> GetUsersAsync();
    }
}
