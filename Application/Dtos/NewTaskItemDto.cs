using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class NewTaskItemDto
    {
        public string title {  get; set; }
        public string description { get; set; }
        public int projectid {  get; set; }
    }
}
