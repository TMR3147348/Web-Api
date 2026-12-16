using Entity;
using Repository;
using Zxcvbn;
using Entity.Models; 


namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository repository;

        public UserService(IUserRepository repository)
        {
            this.repository = repository;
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

        public Task<User?> PostLoginAsync(Login login)
        {
            return repository.PostLoginAsync(login);
        }

        public Task<User?> PostAsync(User user)
        {
            return repository.AddUserAsync(user);
        }

        public Task<bool> PutAsync(int id, User user)
        {
            return repository.UpdateUserAsync(id, user);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return repository.DeleteUserAsync(id);
        }
    }
}

