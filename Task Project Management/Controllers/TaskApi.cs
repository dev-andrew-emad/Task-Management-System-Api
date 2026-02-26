using System.Security.Claims;
using Application.Dtos;
using Application.IServices;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Task_Project_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskApi : ControllerBase
    {
        private readonly ItaskServices _taskservices;
        public TaskApi(ItaskServices taskservices)
        {
            _taskservices = taskservices;
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpGet("AllTasks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>>GetAllTasks()
        {
            var result = await _taskservices.GetAllTask();
            return Ok(result);
        }
        [Authorize]
        [HttpGet("MyTasks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>>GetMyTasks()
        {
            int userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _taskservices.GetMyTasks(userid);
            return Ok(result);
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpGet("{taskid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskItemDto>>GetTaskById(int taskid)
        {
            if(taskid<=0)
            {
                return BadRequest();
            }
            var result=await _taskservices.GetTaskById(taskid);
            if(result==null)
            {
                return BadRequest();
            }
            else
            {
                return Ok(result);
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>AddNewTask(NewTaskItemDto newTaskItem)
        {
            if(string.IsNullOrEmpty(newTaskItem.title)||string.IsNullOrEmpty(newTaskItem.description)||newTaskItem.projectid<=0)
            {
                return BadRequest();
            }
            var task=await _taskservices.AddNewTask(newTaskItem);
            if( task==null)
            {
                return BadRequest();
            }
            else
            {
                return CreatedAtAction(nameof(GetTaskById), new { taskid = task.Id }, task);
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>UpdateTask(int taskid,UpdateTaskItemDto updateTaskItem)
        {
            if (taskid <= 0 || string.IsNullOrEmpty(updateTaskItem.title) || string.IsNullOrEmpty(updateTaskItem.description)) 
            {
                return BadRequest();
            }
            bool result=await _taskservices.UpdateTask(taskid, updateTaskItem);
            if(!result)
            {
                return BadRequest();
            }
            else
            {
                return Ok("Task Updated Successfully");
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>DeleteTask(int taskid)
        {
            if(taskid<=0)
            {
                return BadRequest();
            }
            bool result=await _taskservices.DeleteTask(taskid);
            if(!result)
            {
                return BadRequest();
            }
            else
            {
                return Ok("Task Deleted Successfully");
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPut("AssignTask")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>AssignTask(int taskid,int userid)
        {
            if(taskid<=0||userid<=0)
            {
                return BadRequest();
            }
            bool result=await _taskservices.AssignTask(taskid,userid);
            if(!result)
            {
                return BadRequest();
            }
            else
            {
                return Ok($"Task {taskid} Assigned To User {userid}");
            }
        }
        [Authorize]
        [HttpPut("ChangeTaskStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>ChangeTaskStatus(int taskid,Taskitemstatus status)
        {
            if(taskid<=0)
            {
                return BadRequest();
            }
            int userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            bool result = await _taskservices.ChangeTaskStatus(taskid, userid, status);
            if(!result)
            {
                return BadRequest();
            }
            else
            {
                return Ok("Task Status Changed Successfully");
            }
        }

    }
}
