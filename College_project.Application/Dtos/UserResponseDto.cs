using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Dtos
{
    public class UserResponseDto
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public int RoleID { get; set; }

        public string RoleName { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Token { get; set;  }
    }
}
