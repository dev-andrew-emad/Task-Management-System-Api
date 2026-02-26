using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProjectRepository
    {
        Task<int>AddProject(Project project);
        Task<bool>UpdateProject(Project project);
        Task<bool>DeleteProject(int projectid);
        Task<Project> GetProjectById(int id);
        Task<List<Project>> GetAllProjects();
        Task<bool>IsExist(int projectid);

    }
}
