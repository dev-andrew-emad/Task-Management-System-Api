using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Application.Dtos
{
    public class NewUserDto
    {
        public string username {  get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public UserRole role { get; set; }

    }
}
