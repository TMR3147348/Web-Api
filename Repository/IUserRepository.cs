using Entity;
using Entity.Models; 
namespace Repository
{
    public interface IUserRepository
    {
        Task<User?> AddUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<User?> GetUserByIdAsync(int id);
        Task<List<User>> GetUsersAsync();
        Task<User?> PostLoginAsync(Login login);
        //The build fails here: UserRepository.UpdateUserAsync must return Task<bool?> exactly like this interface member. Make the two signatures match
        Task<bool?> UpdateUserAsync(int id, User user);
        Task<bool> UserHasOrdersAsync(int id);
    }
}