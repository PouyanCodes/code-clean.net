
using MediatR;
using AutoMapper;
using System.Text;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using MaWeb.Application.Models.Identity;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Identity;
using MaWeb.Application.Features.Identity.Requests.Queries;
using Code.Clean.net.RazorPages.Components.Implementations.Base;

namespace Code.Clean.net.RazorPages.Components.Implementations
{
    public class AuthService : BaseHttpService, IAuthService
    {
        private readonly IClient _httpClient;
        private readonly IMapper _mapper;
        private readonly JwtSettings _jwtSettings;

        public AuthService(IOptions<JwtSettings> jwtSettings,
            IMapper mapper,
            IClient httpClient,
            ILocalStorageService localStorageService) : base(httpClient, localStorageService)
        {
            _httpClient = httpClient;
            _mapper = mapper;
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateJwtToken(int userId, string username, string role)
        {
            var token = _httpClient.ApiLogin(new JwtLoginRequest
            {
                UserId = userId.ToString(),
                RoleId = role
            });

            return token.Result.Token;
        }


        public void ApiLogin(string token)
        {
            _localStorage.SetStorageValue("token", token);
        }


        public void ApiLogout()
        {
            _localStorage.ClearStorage(new List<string>() { "token" });
        }

        #region Queries

        public async Task<int> GetRoleByUserId(int userId)
        {
            AddBearerToken();
            return await _httpClient.GetRoleByUserId(userId);
        }

        public async Task<bool> CheckPermission(int roleId, int permissionId)
        {
            AddBearerToken();
            return await _httpClient.CheckPermission(roleId, permissionId); ;
        }

        public async Task<UserVM> GetUserById(int id)
        {
            AddBearerToken();
            var user = await _httpClient.GetUserById(id);
            return _mapper.Map<UserVM>(user);
        }

        public async Task<UserVM> GetUserByPhoneNumber(string phoneNumber)
        {
            var user = await _httpClient.GetUserByMobile(phoneNumber);
            return _mapper.Map<UserVM>(user);
        }

        public async Task<bool> UserExistsById(int id)
        {
            AddBearerToken();
            return await _httpClient.UserExistsById(id);
        }

        public async Task<bool> UserExistsByPhoneNumber(string phoneNumber)
        {
            return await _httpClient.UserExistsByMobile(phoneNumber);
        }


        #endregion
    }
}
