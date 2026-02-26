using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Application.IServices;
using Domain;
using Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;


namespace Application.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userrepo;
        private readonly JwtSettings _jwtsettings;
        private readonly IMemoryCache _cashe;
        public UserServices(IUserRepository userrepo,IOptions<JwtSettings>jwtsettings,IMemoryCache cashe)
        {
            _userrepo = userrepo;
            _jwtsettings = jwtsettings.Value;
            _cashe = cashe;
        }

        public async Task<UserDto> AddUser(NewUserDto newUserDto)
        {
            var user = new User
            {
                Username = newUserDto.username,
                Email = newUserDto.email,
                Password = newUserDto.password,
                Role = newUserDto.role,
                IsActive = true
            };
            int userid=await _userrepo.AddUser(user);
            if(userid!=0)
            {
                ClearUsersCashe();
                UserDto userDto = new UserDto();
                userDto.id = userid;
                userDto.username = user.Username;
                userDto.email = user.Email;
                userDto.role = user.Role;
                userDto.isactive=user.IsActive;
                return userDto;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> ChangePassword(int userid, ChangePasswordDto changePasswordDto)
        {
            var user=await _userrepo.GetById(userid);
            if (user == null)
                throw new Exception("User Is Not Found");
            bool varify = _userrepo.VarifyPassword(user, user.Password, changePasswordDto.oldpassword);
            if (!varify)
                throw new Exception("Old Password Is Wrong");

            return await _userrepo.ChangePassword(userid, changePasswordDto.newpassword);
        }

        public async Task<bool> ChangeRole(int userid, UserRole role)
        {
            bool exist=await _userrepo.IsExist(userid);
            if (!exist)
                throw new Exception("User Is Not Found");

            User user = new User
            {
                Id = userid,
                Role = role
            };
            ClearUsersCashe();
            return await _userrepo.ChangeRole(user);
        }

        public async Task<bool> DeleteUser(int userid)
        {
            var user = await _userrepo.GetById(userid);
            if (user == null)
                throw new Exception("User Is Not Found");

            if (user.IsActive == false)
                throw new Exception("User Is Already Not Active");

            ClearUsersCashe();
            return await _userrepo.DeleteUser(userid);
        }

        public async Task<List<UserDto>> GetAllUsers()
        {
            string cashekey = "users";
            if (!_cashe.TryGetValue(cashekey, out List<UserDto> usersdtolist))
            {
                var userslist = await _userrepo.GetAllUsers();

                usersdtolist = userslist.Select(u => new UserDto
                {
                    id = u.Id,
                    username = u.Username,
                    email = u.Email,
                    role = u.Role,
                    isactive = u.IsActive,
                }).ToList();

                var option = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
                _cashe.Set(cashekey,usersdtolist,option);
            }
            return usersdtolist;
        }


        public async Task<bool> UpdateUser(int userid, UpdateUserDto updateUserDto)
        {
            bool exist=await _userrepo.IsExist(userid);
            if (!exist)
                throw new Exception("User Is Not Found");

            User user = new User
            {
                Id = userid,
                Username = updateUserDto.username,
                Email = updateUserDto.email
            };
            ClearUsersCashe();
            return await _userrepo.UpdateUser(user);
        }
        private string GenerateAccsessToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Role.ToString().Trim())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtsettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtsettings.Issuer,
                audience: _jwtsettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtsettings.Durationhours),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<string> GenerateRefreshTokenAsync(int userid)
        {
            var randombytes = RandomNumberGenerator.GetBytes(64);
            string refreshtoken = Convert.ToBase64String(randombytes);
            string hashrefreshtoken=HashToken(refreshtoken);
            var newrefreshtoken = new RefreshToken
            {
                Userid = userid,
                Token = hashrefreshtoken,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };
            bool result = await _userrepo.AddRefreshToken(newrefreshtoken);
            if (result)
            {
                return refreshtoken;
            }
            else
            {
                return "";
            }
        }

        public async Task<AuthResponseDto> Login(LoginDto loginDto)
        {
            var user = await _userrepo.Login(loginDto.username, loginDto.password);
            if (user == null)
                throw new Exception("Wrong Username Or Password");

            return new AuthResponseDto
            {
                accesstoken = GenerateAccsessToken(user),
                refreshtoken = await GenerateRefreshTokenAsync(user.Id)
            };

            
        }
        public string HashToken(string token)
        {
            using var sha = SHA256.Create();
            {
                var bytes=Encoding.UTF8.GetBytes(token);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public async Task<string> RefreshToken(string refreshToken)
        {
            string hashtoken=HashToken(refreshToken);
            var token=await _userrepo.GetRefreshToken(hashtoken);
            if (token == null)
                throw new Exception("Token Is Not Found");
            if (token.ExpiryDate < DateTime.UtcNow)
                throw new Exception("Token Is Expired");
            if (token.IsRevoked)
                throw new Exception("Token Is Revoked");

            var user = await _userrepo.GetById(token.Userid);

            if(user!=null)
            {
                return GenerateAccsessToken(user);
            }
            else
            {
                return "";
            }

        }

        public async Task LogOut(int userid)
        {
             await _userrepo.LogOut(userid);
        }
        public void ClearUsersCashe()
        {
            string cashekey = "users";
            _cashe.Remove(cashekey);
        }

        public async Task<UserDto> GetUserById(int userid)
        {
            var user=await _userrepo.GetById(userid);
            if (user == null)
                throw new Exception("User Is Not Found");
            UserDto userDto = new UserDto
            {
                id = user.Id,
                username = user.Username,
                email = user.Email,
                role = user.Role,
                isactive = user.IsActive
            };
            return userDto;
        }
    }
}
