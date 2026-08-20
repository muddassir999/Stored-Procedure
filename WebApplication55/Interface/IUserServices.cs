using WebApplication55.dto;
using WebApplication55.model;
namespace WebApplication55.Interface
{
    public interface IUserServices
    {
        public Task<AuthResponseDto> AddUser(UserRegister userdto);

        void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt);

        public Task<UserLoginSession> AddLogin(UserLogin userdto);
    }
}
