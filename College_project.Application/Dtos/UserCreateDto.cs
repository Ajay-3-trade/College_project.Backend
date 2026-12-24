using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Dtos
{
    public class UserCreateDto
    {
        // User table
        public string? UserName { get; set; }

        public string? Password { get; set; }

        public string? Email { get; set; }

        public int RoleID { get; set; }

        // UserDetails table



        //public int UserID { get; set; }


        public string? FullName { get; set; }

        public DateTime DOB { get; set; }

        public string? Gender { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? Department { get; set; }

        public int Year { get; set; }
    }
}
