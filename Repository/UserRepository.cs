using Entity;
using Microsoft.EntityFrameworkCore;

using Entity.Models; 

namespace Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly JewlaryShopContext db;

        public UserRepository(JewlaryShopContext db)
        {
            this.db = db;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await db.Users.AsNoTracking().ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == id);

            return user == null ? null : user;
        }

        public async Task<User?> PostLoginAsync(Login login)
        {
            var user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user =>
                    user.Email == login.email &&
                    user.Password == login.password);

            return user == null ? null : user;
        }

        public async Task<User?> AddUserAsync(User user)
        {
            var emailAlreadyExists = await db.Users
                .AnyAsync(existingUser => existingUser.Email == user.Email);

            if (emailAlreadyExists)
                return null;

            var newuser = new User()
            {
                Email = user.Email,
                Password = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName
            }
            ;   


            db.Users.Add(newuser);
            await db.SaveChangesAsync();

            user.Id = newuser.Id;
            return user;
        }

        public async Task<bool> UpdateUserAsync(int id, User user)
        {
            var dbUser = await db.Users.FirstOrDefaultAsync(existingUser => existingUser.Id == id);

            if (dbUser == null)
                return null;

            var emailAlreadyExists = await db.Users
                .AnyAsync(existingUser => existingUser.Email == user.Email && existingUser.Id != id);

            if (emailAlreadyExists)
                return false;

            dbUser.Email = user.Email ?? dbUser.Email;
            dbUser.Password = user.Password ?? dbUser.Password;
            dbUser.FirstName = user.FirstName ?? dbUser.FirstName;
            dbUser.LastName = user.LastName ?? dbUser.LastName;

            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var dbUser = await db.Users.FirstOrDefaultAsync(user => user.Id == id);

            if (dbUser == null)
                return false;

            db.Users.Remove(dbUser);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UserHasOrdersAsync(int id)
        {
            return await db.Orders.AnyAsync(order => order.UserId == id);
        }
    }
}