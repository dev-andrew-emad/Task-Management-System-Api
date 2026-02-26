using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Application.Dtos
{
    public class UserDto
    {
        public int id {  get; set; }
        public string username {  get; set; }
        public string email {  get; set; }
        public UserRole role { get; set; }
        public bool isactive {  get; set; }
    }
}
