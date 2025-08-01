
using Code.Clean.net.RazorPages.Models.ModelViews.Identity;

namespace Code.Clean.net.RazorPages.Components.Contracts
{
    public interface IAuthService
    {
        // Queries

        Task<int> GetRoleByUserId(int userId);
        Task<bool> CheckPermission(int roleId, int permissionId);
        Task<UserVM> GetUserById(int id);
        Task<UserVM> GetUserByPhoneNumber(string phoneNumber);
        Task<bool> UserExistsById(int id);
        Task<bool> UserExistsByPhoneNumber(string phoneNumber);


        // Commands

        string GenerateJwtToken(int userId, string username, string role);
        void ApiLogin(string token);
        void ApiLogout();
    }
}
