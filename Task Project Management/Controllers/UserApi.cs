using System.Security.Claims;
using Application.Dtos;
using Application.IServices;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Task_Project_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserApi : ControllerBase
    {
        private readonly IUserServices _userservices;
        public UserApi(IUserServices userservices)
        {
            _userservices = userservices;
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UserDto>>AddNewUser(NewUserDto newUser)
        {
            if (string.IsNullOrEmpty(newUser.username)||string.IsNullOrEmpty(newUser.email)||string.IsNullOrEmpty(newUser.password))
            {
                return BadRequest("Some Fields Are Required");
            }
            var user=await _userservices.AddUser(newUser);
            if(user==null)
            {
                return BadRequest();
            }
            else
            {
                return CreatedAtAction(nameof(GetUserById),new {userid=user.id},user);
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<UserDto>>>GetAllUsers()
        {
            var result=await _userservices.GetAllUsers();
            return Ok(result);
        }
        [Authorize]
        [HttpPut("Update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>UpdateUser(UpdateUserDto updateUser)
        {
            if(string.IsNullOrEmpty(updateUser.username)||string.IsNullOrEmpty(updateUser.email))
            {
                return BadRequest("Some Fields Are Required");
            }
            int userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            bool result=await _userservices.UpdateUser(userid, updateUser);
            if(result)
            {
                return Ok("Information Updated Successfully");
            }
            else
            {
                return BadRequest();
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>DeleteUser(int userid)
        {
            if(userid<=0)
            {
                return BadRequest();
            }
            bool result=await _userservices.DeleteUser(userid);
            if(result)
            {
                return Ok("User Deleted Successfully");
            }
            else
            {
                return BadRequest();
            }
        }
        [Authorize]
        [HttpPut("ChangePassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>ChangePassword(ChangePasswordDto changePasswordDto)
        {
            if(string.IsNullOrEmpty(changePasswordDto.oldpassword)||string.IsNullOrEmpty(changePasswordDto.newpassword))
            {
                return BadRequest("Some Fields Are Required");
            }
            int userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            bool result = await _userservices.ChangePassword(userid, changePasswordDto);
            if(result)
            {
                return Ok("Password Changed Successfully");
            }
            else
            {
                return BadRequest();
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPut("ChangeRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>ChangeRole(int userid,UserRole userRole)
        {
            if(userid<=0)
            {
                return BadRequest();
            }
            bool result=await _userservices.ChangeRole(userid, userRole);
            if(result)
            {
                return Ok("UserRole Changed Successfully");
            }
            else
            {
                return BadRequest();
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpGet("{userid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UserDto>>GetUserById(int userid)
        {
            if(userid<=0)
            {
                return BadRequest();
            }
            var user=await _userservices.GetUserById(userid);
            if(user!=null)
            {
                return Ok(user);
            }
            else
            {
                return BadRequest();

            }
        }
    }
}
