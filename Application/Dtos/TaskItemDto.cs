using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Application.Dtos
{
    public class TaskItemDto
    {
        public int Id { get; set; }
        public string title {  get; set; }
        public string description { get; set; }
        public Taskitemstatus status { get; set; }
        public DateTime duedate { get; set; }
        public int projectid {  get; set; }
        public int? assignedto { get; set; }
    }
}
