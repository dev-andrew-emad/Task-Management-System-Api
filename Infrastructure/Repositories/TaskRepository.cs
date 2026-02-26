using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddTask(TaskItem taskItem)
        {
            _context.TaskItems.Add(taskItem);
            await _context.SaveChangesAsync();
            return taskItem.Id;
        }

        public async Task<bool> AssignTask(int taskid, int userid)
        {
            var taskitem=await _context.TaskItems.FirstOrDefaultAsync(t=>t.Id== taskid);
            taskitem.AssignedTo = userid;
            taskitem.Status = Taskitemstatus.Inprogress;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangeTaskStatus(TaskItem taskitem)
        {
            var existtask=await _context.TaskItems.FirstOrDefaultAsync(t=>t.Id== taskitem.Id);
            existtask.Status = taskitem.Status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTask(int taskId)
        {
            var taskitem=await _context.TaskItems.FirstOrDefaultAsync(t=>t.Id== taskId);
            _context.TaskItems.Remove(taskitem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TaskItem>> GetAllTasks()
        {
            return await _context.TaskItems.ToListAsync();
        }

        public async Task<List<TaskItem>> GetMyTasks(int userid)
        {
            return await _context.TaskItems.Where(t=>t.AssignedTo==userid).ToListAsync();
        }

        public async Task<TaskItem> GetTaskById(int taskId)
        {
            return await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
        }

        public async Task<bool> IsExist(int taskId)
        {
            return await _context.TaskItems.AnyAsync(t=>t.Id==taskId);
        }

        public async Task<bool> UpdateTask(TaskItem taskItem)
        {
            var existtask = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == taskItem.Id);
            existtask.Title= taskItem.Title;
            existtask.Description= taskItem.Description;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
