using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Entities
{
   public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string email { get; set; }

        public int RoleID { get; set; }   // foreign keyyyyy
        public DateTime CreatedAt { get; set; }


        // Navigation Properties
        public Role Role { get; set; }
        public UserDetails UserDetails { get; set; }    
        public IList<Attendance> Attendances { get; set; }= new List<Attendance>();
        public IList<Attendance> RecordedAttendances { get; set; }
            = new List<Attendance>();
    





}
}
