using Entity;
using Microsoft.EntityFrameworkCore;
using MyWebApi.Models;
using ApiUser = Entity.User;
using DbUser = MyWebApi.Models.User;

namespace Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly JewlaryShopContext db;

        public UserRepository(JewlaryShopContext db)
        {
            this.db = db;
        }

        public async Task<List<ApiUser>> GetUsersAsync()
        {
            return await db.Users
                .AsNoTracking()
                .Select(user => new ApiUser
                {
                    id = user.id,
                    email = user.Email,
                    firstname = user.FirstName,
                    lastname = user.LastName
                })
                .ToListAsync();
        }

        public async Task<ApiUser?> GetUserByIdAsync(int id)
        {
            var user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.id == id);

            return user == null ? null : ToApiUser(user);
        }

        public async Task<ApiUser?> PostLoginAsync(Login login)
        {
            var user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user =>
                    user.Email == login.email &&
                    user.Password == login.password);

            return user == null ? null : ToApiUser(user);
        }

        public async Task<ApiUser?> AddUserAsync(ApiUser user)
        {
            var emailAlreadyExists = await db.Users
                .AnyAsync(existingUser => existingUser.Email == user.email);

            if (emailAlreadyExists)
                return null;

            var dbUser = new DbUser
            {
                Email = user.email,
                Password = user.password,
                FirstName = user.firstname,
                LastName = user.lastname
            };

            db.Users.Add(dbUser);
            await db.SaveChangesAsync();

            user.id = dbUser.id;
            return user;
        }

        public async Task<bool> UpdateUserAsync(int id, ApiUser user)
        {
            var dbUser = await db.Users.FirstOrDefaultAsync(existingUser => existingUser.id == id);

            if (dbUser == null)
                return false;

            var emailAlreadyExists = await db.Users
                .AnyAsync(existingUser => existingUser.Email == user.email && existingUser.id != id);

            if (emailAlreadyExists)
                return false;

            dbUser.Email = user.email;
            dbUser.Password = user.password;
            dbUser.FirstName = user.firstname;
            dbUser.LastName = user.lastname;

            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var dbUser = await db.Users.FirstOrDefaultAsync(user => user.id == id);

            if (dbUser == null)
                return false;

            db.Users.Remove(dbUser);
            await db.SaveChangesAsync();
            return true;
        }

        private static ApiUser ToApiUser(DbUser user)
        {
            return new ApiUser
            {
                id = user.id,
                email = user.Email,
                password = user.Password,
                firstname = user.FirstName,
                lastname = user.LastName
            };
        }
    }
}