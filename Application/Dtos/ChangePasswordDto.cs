using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ChangePasswordDto
    {
        public string oldpassword {  get; set; }
        public string newpassword { get; set; }
    }
}
