using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Dtos
{
    public class AttendanceCreateDto
    {
        public int UserID { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; }

        public string Course { get; set; }  //ekjqqdjqgh

        public int RecordedBy { get; set; } //ydwegjfugewfewuyfgeuq
    }
}
