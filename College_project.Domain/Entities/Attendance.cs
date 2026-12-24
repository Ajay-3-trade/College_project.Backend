using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Entities
{
   public class Attendance
    {
        public int AttendanceID { get; set; }
        public int UserID {  get; set; }  //foreign keyyyyyy
        public DateTime date { get; set; }
        public string status { get; set; }  
        public string course {  get; set; }
         public int RecordedBy {  get; set; }  //foreign keyyyyyy

        // Navigation Properties
        public User User { get; set; }

        public User RecordedByUser { get; set; }

    }
}
