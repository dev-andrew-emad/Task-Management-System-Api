using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProjectRepository: IProjectRepository
    {
        private readonly AppDbContext _context;
        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddProject(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project.Id;
        }

        public async Task<bool> DeleteProject(int projectid)
        {
            var project=await _context.Projects.FirstOrDefaultAsync(p=>p.Id== projectid);
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Project>> GetAllProjects()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project> GetProjectById(int id)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> IsExist(int projectid)
        {
            return await _context.Projects.AnyAsync(p=>p.Id == projectid);
        }

        public async Task<bool> UpdateProject(Project project)
        {
            var existproject = await _context.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);
            existproject.Name= project.Name;
            existproject.Description= project.Description;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
