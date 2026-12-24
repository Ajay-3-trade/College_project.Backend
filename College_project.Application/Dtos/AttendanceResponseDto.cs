using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Dtos
{
    public class AttendanceResponseDto
    {
        public int AttendanceID { get; set; }

        public int UserID { get; set; }

        public string StudentName { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; }

        public string Course { get; set; }

        public int RecordedBy { get; set; }

        public string FacultyName { get; set; }
    }
}
