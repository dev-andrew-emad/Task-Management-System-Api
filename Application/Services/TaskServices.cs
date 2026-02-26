using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Application.IServices;
using Domain;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class TaskServices : ItaskServices
    {
        private readonly ITaskRepository _taskrepository;
        private readonly IUserRepository _userRepository;
        public TaskServices(ITaskRepository taskrepository, IUserRepository userRepository)
        {
            _taskrepository = taskrepository;
            _userRepository = userRepository;
        }

        public async Task<TaskItemDto> AddNewTask(NewTaskItemDto taskItemDto)
        {
            var taskitem = new TaskItem
            {
                Title = taskItemDto.title,
                Description = taskItemDto.description,
                Status = Taskitemstatus.Pending,
                DueDate = DateTime.Now,
                Projectid = taskItemDto.projectid,
            };
            int taskitemid=await _taskrepository.AddTask(taskitem);
            if(taskitemid!=0)
            {
                TaskItemDto taskdto = new TaskItemDto
                {
                    Id = taskitemid,
                    title = taskitem.Title,
                    description = taskitem.Description,
                    status = taskitem.Status,
                    duedate = taskitem.DueDate,
                    projectid = taskitem.Projectid,
                    assignedto = taskitem.AssignedTo
                };
                return taskdto;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> AssignTask(int taskid, int userid)
        {
            bool taskexist = await _taskrepository.IsExist(taskid);
            if (!taskexist)
                throw new Exception("Task Is Not Found");
            var user=await _userRepository.GetById(userid);
            if (user == null)
                throw new Exception("User Is Not Found");
            if (user.IsActive == false)
                throw new Exception("This User Is Not Active");
            return await _taskrepository.AssignTask(taskid, userid);
        }

        public async Task<bool> ChangeTaskStatus(int taskid,int userid, Taskitemstatus status)
        {
            var taskitem=await _taskrepository.GetTaskById(taskid);
            if (taskitem==null)
                throw new Exception("Task Is Not Found");

            if (taskitem.AssignedTo != userid)
                throw new Exception("This Task Is Not Yours");

            var task = new TaskItem
            {
                Id = taskid,
                Status = status
            };
            return await _taskrepository.ChangeTaskStatus(task);
        }

        public async Task<bool> DeleteTask(int taskId)
        {
            bool exist = await _taskrepository.IsExist(taskId);
            if (!exist)
                throw new Exception("Task Is Not Found");

            return await _taskrepository.DeleteTask(taskId);
        }

        public async Task<List<TaskItemDto>> GetAllTask()
        {
            var tasklist = await _taskrepository.GetAllTasks();
            var taskdtolist=new List<TaskItemDto>();
            taskdtolist = tasklist.Select(t => new TaskItemDto
            {
                Id = t.Id,
                title = t.Title,
                description = t.Description,
                status = t.Status,
                duedate = t.DueDate,
                projectid = t.Projectid,
                assignedto = t.AssignedTo

            }).ToList();
            return taskdtolist;
        }

        public async Task<List<TaskItemDto>> GetMyTasks(int userid)
        {
            var tasklist = await _taskrepository.GetMyTasks(userid);
            var taskdtolist = new List<TaskItemDto>();
            taskdtolist = tasklist.Select(t => new TaskItemDto
            {
                Id = t.Id,
                title = t.Title,
                description = t.Description,
                status = t.Status,
                duedate = t.DueDate,
                projectid = t.Projectid,
                assignedto = t.AssignedTo

            }).ToList();
            return taskdtolist;
        }

        public async Task<TaskItemDto> GetTaskById(int taskId)
        {
           var task=await _taskrepository.GetTaskById(taskId);
            if (task == null)
                throw new Exception("Task Is Not Found");
            TaskItemDto taskdto = new TaskItemDto
            {
                Id = task.Id,
                title = task.Title,
                description = task.Description,
                status = task.Status,
                duedate = task.DueDate,
                projectid = task.Projectid,
                assignedto = task.AssignedTo
            };
            return taskdto;
        }

        public async Task<bool> UpdateTask(int taskid, UpdateTaskItemDto taskItemDto)
        {
            bool exist = await _taskrepository.IsExist(taskid);
            if (!exist)
                throw new Exception("Task Is Not Found");
            var task = new TaskItem
            {
                Id = taskid,
                Title = taskItemDto.title,
                Description = taskItemDto.description,
            };
            return await _taskrepository.UpdateTask(task);
        }
    }
}
