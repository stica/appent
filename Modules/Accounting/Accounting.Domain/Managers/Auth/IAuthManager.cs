using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Views;

namespace Accounting.Domain.Managers
{
    public interface IAuthManager
    {
        Task<UserView?> LoginAsync(string username, string password);
        Task<int> RegisterAsync(RegisterUserCommand command);
        Task<UserView?> GetUserByIdAsync(int userId);
        Task<UserView?> GetUserByUsernameAsync(string username);
    }
}
