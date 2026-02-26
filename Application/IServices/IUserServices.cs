using Application.Dtos;
using Domain;

namespace Application.IServices
{
    public interface IUserServices
    {
        Task<UserDto>AddUser(NewUserDto newUserDto);
        Task<AuthResponseDto>Login(LoginDto loginDto);
        Task<bool>UpdateUser(int userid, UpdateUserDto updateUserDto);
        Task<bool> ChangeRole(int userid, UserRole role);
        Task<bool>ChangePassword(int userid,ChangePasswordDto changePasswordDto);
        Task<List<UserDto>> GetAllUsers();
        Task<bool>DeleteUser(int userid);
        Task<string>RefreshToken(string refreshToken);
        Task LogOut(int userid);
        Task<UserDto> GetUserById(int userid);
    }
}
