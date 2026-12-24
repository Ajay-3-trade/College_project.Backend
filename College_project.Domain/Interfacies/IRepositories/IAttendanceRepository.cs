using College_project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Interfacies.IRepositories
{
   public interface IAttendanceRepository
    {
        List<Attendance> GetAttendances();

        Attendance GetAttendanceById(int id);

        int InsertAttendance(Attendance attendance);

        Attendance UpdateAttendance(Attendance attendance);

        bool DeleteAttendance(int id);
    }
}
