using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<int> AddUser(User user);
        Task<bool> UpdateUser(User updateduser);
        Task<bool> DeleteUser(int userid);
        Task<User> GetById(int id);
        Task<List<User>> GetAllUsers();
        bool VarifyPassword(User user,string hashedpassword,string providedpassword);
        Task<User>Login(string username,string password);
        Task<bool>IsExist(int userid);
        Task<bool>ChangeRole(User updateduser);
        Task<bool>ChangePassword(int userid,string newpassword);
        Task<bool> AddRefreshToken(RefreshToken refreshToken);
        Task<RefreshToken> GetRefreshToken(string refreshtoken);
        Task LogOut(int userid);
    }
}
