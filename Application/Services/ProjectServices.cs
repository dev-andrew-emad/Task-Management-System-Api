using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Application.IServices;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class ProjectServices : IProjectServices
    {
        private readonly IProjectRepository _projectrebo;
        public ProjectServices(IProjectRepository projectrebo)
        {
            _projectrebo = projectrebo;
        }

        public async Task<ProjectDto> AddNewProject(int userid,NewProjectDto newProject)
        {
            var project = new Project
            {
                Name = newProject.name,
                Description = newProject.description,
                CreatedAt = DateTime.Now,
                CreatedBy = userid
            };
            int projectid = await _projectrebo.AddProject(project);
            if(projectid!=0)
            {
                ProjectDto projectDto = new ProjectDto
                {
                    Id = projectid,
                    Name = project.Name,
                    Description = project.Description,
                    createdat = project.CreatedAt,
                    createdby = project.CreatedBy,
                };
                return projectDto;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteProject(int projectid)
        {
            bool isprojectexist=await _projectrebo.IsExist(projectid);
            if (!isprojectexist)
                throw new Exception("Project Is Not Found");
            return await _projectrebo.DeleteProject(projectid);
        }

        public async Task<List<ProjectDto>> GetAllProjects()
        {
            var projectlist=await _projectrebo.GetAllProjects();
            var projectdtolist=new List<ProjectDto>();
            projectdtolist = projectlist.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                createdat = p.CreatedAt,
                createdby = p.CreatedBy,
            }).ToList();
            return projectdtolist;
        }

        public async Task<ProjectDto> GetProjectById(int projectid)
        {
            var project=await _projectrebo.GetProjectById(projectid);
            if (project == null)
                throw new Exception("Project Is Not Found");

            ProjectDto projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                createdat = project.CreatedAt,
                createdby = project.CreatedBy
            };
            return projectDto;
        }

        public async Task<bool> UpdateProject(int projectid, UpdateProjectDto updateProject)
        {
            bool exist=await _projectrebo.IsExist(projectid);
            if (!exist)
                throw new Exception("Project Is Not Found");
            var project = new Project
            {
                Id = projectid,
                Name = updateProject.name,
                Description = updateProject.description
            };
            return await _projectrebo.UpdateProject(project);
        }
    }
}
