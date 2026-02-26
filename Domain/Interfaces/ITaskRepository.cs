using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<int>AddTask(TaskItem taskItem);
        Task<bool>UpdateTask(TaskItem taskItem);
        Task<bool>DeleteTask(int taskId);
        Task<bool> AssignTask(int taskid, int userid);
        Task<List<TaskItem>>GetMyTasks(int userid);
        Task<TaskItem> GetTaskById(int taskId);
        Task<List<TaskItem>> GetAllTasks();
        Task<bool>IsExist(int taskId);
        Task<bool> ChangeTaskStatus(TaskItem taskitem);
    }
}
