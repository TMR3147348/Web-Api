using Entity;
using Entity.Models; 

namespace Services
{
    public interface IUserService
    {
        Task<bool> DeleteAsync(int id);
        Task<List<User>> GetAsync();
        int PostCheck(string password);
        Task<User?> GetAsync(int id);
        Task<User?> PostAsync(User user);
        Task<User?> PostLoginAsync(Login login);
        Task<bool?> PutAsync(int id, User user);
        Task<bool> UserHasOrdersAsync(int id);
        bool IsPasswordStrong(string password);
    }
}