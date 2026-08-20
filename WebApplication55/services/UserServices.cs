using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebApplication55.Data;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.model;

namespace WebApplication55.services
{
    public class UserServices : IUserServices
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;


        public UserServices(AppDbContext context,IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = Convert.ToBase64String(hmac.Key);
                passwordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            }
        }
        private string GenerateAccessToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserGuid.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.FullName)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        // Refresh Token Generate Karne ka Method
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public async  Task<AuthResponseDto> AddUser(UserRegister userdto)
        {
            CreatePasswordHash(userdto.Password,out string passwordHash,out string passwordSalt);

            var user = new User {
                UserGuid = Guid.NewGuid(),
                FullName =userdto.FullName,
                Email=userdto.Email,
                Phone=userdto.Phone,
                PasswordHash=passwordHash,
                PasswordSalt=passwordSalt,
                IsActive=1,
                IsEmailVerified=0,
                CreatedAt=DateTime.Now, 
                UpdatedAt=DateTime.Now,
            };


            var parameter = new[]{
                new SqlParameter("@UserGuid",user.UserGuid),
                new SqlParameter("@FullName",user.FullName),
                new SqlParameter("@Email",user.Email),
                new SqlParameter("@Phone",user.Phone),
                new SqlParameter("@PasswordHash",user.PasswordHash),
                new SqlParameter("@PasswordSalt",user.PasswordSalt),
                new SqlParameter("@IsActive",user.IsActive),
                new SqlParameter("@IsEmailVerified",user.IsEmailVerified),
                new SqlParameter("@CreatedAt",user.CreatedAt),
                new SqlParameter("@UpdatedAt",user.UpdatedAt)
            };
                await _context.Database.ExecuteSqlRawAsync("EXEC Register @UserGuid, @FullName, @Email, @Phone, @PasswordHash, @PasswordSalt, @IsActive, @IsEmailVerified, @CreatedAt, @UpdatedAt", parameter);

          

            return new AuthResponseDto { 
            user=user,
            //AccessToken=accesstoken,
            //Refreshtoken=refreshtoken,
            };


        }

        public async Task<UserLoginSession> AddLogin(UserLogin userdto)
        {
            var userfind = await _context.Users.FirstOrDefaultAsync((x) => x.Email == userdto.Email);
            if (userfind == null)
            {
                throw new UnauthorizedAccessException("Invalid Email or Password");
            }
            var accesstoken = GenerateAccessToken(userfind);
            var refreshtoken = GenerateRefreshToken();
            var parameter = new[] {
            new SqlParameter("@UserId",userfind.UserId),
            new SqlParameter("@AccessToken",accesstoken),
            new SqlParameter("@RefreshToken",refreshtoken),
            new SqlParameter("@IpAddress",userdto.IpAddress),
            new SqlParameter("@DeviceInfo",userdto.DeviceInfo),
            new SqlParameter("@IsActive", true),
        new SqlParameter("@LoginTime", DateTime.UtcNow),
        new SqlParameter("@LogoutTime", DBNull.Value)
            };
           await _context.Database.ExecuteSqlRawAsync("EXEC UserSession @UserId,@AccessToken,@RefreshToken, @IpAddress, @DeviceInfo,@IsActive,@LoginTime,@LogoutTime", parameter);

            return new UserLoginSession { Message = "Login Add Successfull", AccessToken = accesstoken, RefreshToken = refreshtoken };
        }
    }
}
