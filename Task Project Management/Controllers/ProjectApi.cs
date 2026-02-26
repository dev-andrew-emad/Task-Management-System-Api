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
    public class ProjectApi : ControllerBase
    {
        private readonly IProjectServices _projectServices;
        public ProjectApi(IProjectServices projectServices)
        {
            _projectServices = projectServices;
        }
        [Authorize(Roles ="Manager")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>AddProject(NewProjectDto newProjectDto)
        {
            if(string.IsNullOrEmpty(newProjectDto.name)||string.IsNullOrEmpty(newProjectDto.description))
            {
                return BadRequest();
            }
            int userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var project=await _projectServices.AddNewProject(userid, newProjectDto);
            if(project==null)
            {
                return BadRequest();
            }
            else
            {
                return CreatedAtAction(nameof(GetProjectById), new { projectid = project.Id }, project);
            }
        }
        [Authorize]
        [HttpGet("{projectid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ProjectDto>>GetProjectById(int projectid)
        {
            if(projectid<=0)
            {
                return BadRequest();
            }
            var project=await _projectServices.GetProjectById(projectid);
            if(project==null)
            {
                return BadRequest();
            }
            else
            {
                return Ok(project);
            }
        }
        [Authorize]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<ProjectDto>>>GetAllProjects()
        {
            var result=await _projectServices.GetAllProjects();
            return Ok(result);
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult>UpdateProject(int projectid,UpdateProjectDto updateProject)
        {
            if(string.IsNullOrEmpty(updateProject.name)||string.IsNullOrEmpty(updateProject.description))
            {
                return BadRequest();
            }
            bool result=await _projectServices.UpdateProject(projectid,updateProject);
            if(result)
            {
                return Ok("Project Updated Successfully");
            }
            else
            {
                return BadRequest();
            }
        }
        [Authorize(Roles ="Manager,Admin")]
        [HttpDelete]
        public async Task<ActionResult>DeleteProject(int projectid)
        {
            if(projectid<=0)
            {
                return BadRequest();
            }
            bool result=await _projectServices.DeleteProject(projectid);
            if(result)
            {
                return Ok("Project Deleted Successfully");
            }
            else
            {
                return BadRequest();
            }
        }

    }
}
