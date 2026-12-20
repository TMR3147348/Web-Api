using Entity;
using Repository;
using Zxcvbn;
using Entity.Models; 
using Microsoft.Extensions.Configuration;

namespace Services
{
    public class UserService : IUserService
    {
        IUserRepository repository;
        IConfiguration configuration;

        public UserService(IUserRepository repository, IConfiguration configuration)
        {
             this.repository = repository;
             this.configuration = configuration;
        }

        public Task<List<User>> GetAsync()
        {
            return repository.GetUsersAsync();
        }

        public Task<User?> GetAsync(int id)
        {
            return repository.GetUserByIdAsync(id);
        }

        public int PostCheck(string password)
        {
            if (password == null)
                return 0;
            var result = Core.EvaluatePassword(password);
            int score = result.Score;
            return score;
        }

       public bool IsPasswordStrong(string password)
        {
            int minScore = int.Parse(configuration["PasswordStrength"]);
            return PostCheck(password) >= minScore;
        }
        public Task<User?> PostLoginAsync(Login login)
        {
            return repository.PostLoginAsync(login);
        }

        public Task<User?> PostAsync(User user)
        {
            return repository.AddUserAsync(user);
        }

        public Task<bool?> PutAsync(int id, User user)
        {
            return repository.UpdateUserAsync(id, user);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return repository.DeleteUserAsync(id);
        }

        public Task<bool> UserHasOrdersAsync(int id)
        {
            return repository.UserHasOrdersAsync(id);
        }
    }
}

