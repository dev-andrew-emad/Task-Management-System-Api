using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Domain;

namespace Application.IServices
{
    public interface ItaskServices
    {
        Task<TaskItemDto>AddNewTask(NewTaskItemDto taskItemDto);
        Task<bool>UpdateTask(int taskid,UpdateTaskItemDto taskItemDto);
        Task<bool>DeleteTask(int taskId);
        Task<List<TaskItemDto>> GetAllTask();
        Task<List<TaskItemDto>> GetMyTasks(int userid);
        Task<bool>ChangeTaskStatus(int taskid,int userid,Taskitemstatus status);
        Task<TaskItemDto>GetTaskById(int taskId);
        Task<bool> AssignTask(int taskid, int userid);
    }
}
