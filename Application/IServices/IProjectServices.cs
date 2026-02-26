using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;

namespace Application.IServices
{
    public interface IProjectServices
    {
        Task<ProjectDto>AddNewProject(int userid,NewProjectDto newProject);
        Task<List<ProjectDto>> GetAllProjects();
        Task<bool>UpdateProject(int projectid,UpdateProjectDto updateProject);
        Task<bool>DeleteProject(int projectid);
        Task<ProjectDto> GetProjectById(int projectid);
        
    }
}
