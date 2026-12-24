using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Entities
{
  public class Role
    {
        public int RoleID { get; set; }

        public string RoleName { get; set; }

        public string? Description { get; set; }

        public IList<User> Users { get; set; }
              = new List<User>();


    }
}
