using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title {  get; set; }
        public string Description { get; set; }
        public Taskitemstatus Status { get; set; }
        public DateTime DueDate { get; set; }
        public int Projectid {  get; set; }
        public Project Project { get; set; }
        public int? AssignedTo {  get; set; }
        public User User { get; set; }
    }
}
