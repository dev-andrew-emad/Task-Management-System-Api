using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User>_hasher=new PasswordHasher<User>();
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public string hashpassword(User user, string password)
        {
            return _hasher.HashPassword(user, password);
        }
        public async Task<int> AddUser(User user)
        {
            user.Password=hashpassword(user,user.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.Id;
        }

        public async Task<bool> ChangePassword(int userid, string newpassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userid);
            user.Password=hashpassword(user,newpassword);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(int userid)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userid);
            user.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> IsExist(int userid)
        {
            return await _context.Users.AnyAsync(u=>u.Id == userid);
        }

        public async Task<User> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
            {
                bool varify = VarifyPassword(user, user.Password, password);
                if (varify)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> UpdateUser(User updateduser)
        {
            var user=await _context.Users.FirstOrDefaultAsync(u=>u.Id==updateduser.Id);
            user.Username= updateduser.Username;
            user.Email= updateduser.Email;
            await _context.SaveChangesAsync();
            return true;
        }

        public bool VarifyPassword(User user, string hashedpassword, string providedpassword)
        {
            var result=_hasher.VerifyHashedPassword(user,hashedpassword, providedpassword);
            return result==PasswordVerificationResult.Success;
        }

        public async Task<bool> ChangeRole(User updateduser)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == updateduser.Id);
            user.Role = updateduser.Role;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddRefreshToken(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RefreshToken> GetRefreshToken(string refreshtoken)
        {
            return await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshtoken);
        }

        public async Task  LogOut(int userid)
        {
            await _context.RefreshTokens.Where(r => r.Userid == userid)
                .ExecuteUpdateAsync(x => x
                .SetProperty(t => t.IsRevoked, true));
            
        }
    }
}
