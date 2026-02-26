using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
 

namespace Domain
{
    public class User
    {
        public int Id { get; set; }
        public string Username {  get; set; }
        public string Email {  get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive {  get; set; }
        public ICollection<Project> Projects { get; set; }= new List<Project>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
