using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Entities;
using Accounting.Domain.Contract.Enums;
using Accounting.Domain.Contract.Views;
using Start;
using Start.Common.Classes;
using Start.Infrastructure;
using BCrypt.Net;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class AuthManager : BaseManager, IAuthManager
    {
        public AuthManager(CustomConfigurationProvider appSettings) : base(appSettings)
        {
        }

        public async Task<UserView?> LoginAsync(string username, string password)
        {
            return await ExecuteWithResultAsync<UserView?>(async (ctx) =>
            {
                var query = @"SELECT * FROM [accounting].[User] WHERE Username = @Username";
                var user = await ctx.QueryFirstOrDefaultAsync<User>(query, new { Username = username });

                if (user == null)
                    return null;

                // Verify password
                bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                if (!isValidPassword)
                    return null;

                return new UserView
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CompanyName = user.CompanyName,
                    JibPib = user.JibPib,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                };
            }, MethodInfo.Create(nameof(LoginAsync), new { username }));
        }

        public async Task<int> RegisterAsync(RegisterUserCommand command)
        {
            return await ExecuteInTransactionWithResultAsync<int>(async (ctx) =>
            {
                // Check if username already exists
                var existingUser = await ctx.QueryFirstOrDefaultAsync<User>(
                    "SELECT * FROM [accounting].[User] WHERE Username = @Username OR Email = @Email",
                    new { command.Username, command.Email }
                );

                if (existingUser != null)
                    throw new ArgumentException("Username or email already exists");

                // Hash password
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);

                var user = new User
                {
                    Username = command.Username,
                    Email = command.Email,
                    PasswordHash = passwordHash,
                    CompanyName = command.CompanyName,
                    JibPib = command.JibPib,
                    Role = UserRole.User,
                    CreatedAt = DateTime.UtcNow
                };

                var userId = await ctx.InsertAsync(user);
                return (int)userId;
            }, MethodInfo.Create(nameof(RegisterAsync), command));
        }

        public async Task<UserView?> GetUserByIdAsync(int userId)
        {
            return await ExecuteWithResultAsync<UserView?>(async (ctx) =>
            {
                var query = @"SELECT * FROM [accounting].[User] WHERE Id = @Id";
                var user = await ctx.QueryFirstOrDefaultAsync<User>(query, new { Id = userId });

                if (user == null)
                    return null;

                return new UserView
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CompanyName = user.CompanyName,
                    JibPib = user.JibPib,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                };
            }, MethodInfo.Create(nameof(GetUserByIdAsync), new { userId }));
        }

        public async Task<UserView?> GetUserByUsernameAsync(string username)
        {
            return await ExecuteWithResultAsync<UserView?>(async (ctx) =>
            {
                var query = @"SELECT * FROM [accounting].[User] WHERE Username = @Username";
                var user = await ctx.QueryFirstOrDefaultAsync<User>(query, new { Username = username });

                if (user == null)
                    return null;

                return new UserView
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CompanyName = user.CompanyName,
                    JibPib = user.JibPib,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                };
            }, MethodInfo.Create(nameof(GetUserByUsernameAsync), new { username }));
        }
    }
}
