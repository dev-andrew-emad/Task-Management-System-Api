using System.Security.Claims;
using Application.Dtos;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Task_Project_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApi : ControllerBase
    {
        private readonly IUserServices _userservices;
        public AuthApi(IUserServices userservices)
        {
            _userservices = userservices;
        }
        [HttpPost("Login")]
        public async Task<ActionResult>Login(LoginDto loginDto)
        {
            if(string.IsNullOrEmpty(loginDto.username)||string.IsNullOrEmpty(loginDto.password))
            {
                return BadRequest();
            }
            var result=await _userservices.Login(loginDto);
            return Ok(result);
        }
        [HttpPost("RefreshToken")]
        public async Task<ActionResult>Refresh(string refreshtoken)
        {
            if(string.IsNullOrEmpty(refreshtoken))
            {
                return BadRequest();
            }
            var result=await _userservices.RefreshToken(refreshtoken);
            return Ok(result);
        }
        [Authorize]
        [HttpPost("LogOut")]
        public async Task<ActionResult>LogOut()
        {
            int userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _userservices.LogOut(userid);
            return Ok("Logget Out Successfully");
        }
    }
}
