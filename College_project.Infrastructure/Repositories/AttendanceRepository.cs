
using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using College_project.Infrastructure.Data;
using System;
using System.Collections.Generic;


namespace College_project.Infrastructure.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbcontext dbcontext;

        public AttendanceRepository(AppDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public List<Attendance> GetAttendances()
        {
            return dbcontext.attendances.ToList();
        }

        public Attendance GetAttendanceById(int id)
        {
            var a = dbcontext.attendances.FirstOrDefault(x => x.AttendanceID == id);
            return a;
        }

        public int InsertAttendance(Attendance attendance)
        {
            try
            {
                dbcontext.attendances.Add(attendance);
                dbcontext.SaveChanges();

                return attendance.AttendanceID;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting Attendance", ex);
            }
        }

        public Attendance UpdateAttendance(Attendance attendance)
        {
            try
            {
                dbcontext.attendances.Update(attendance);
                dbcontext.SaveChanges();

                return attendance;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating Attendance", ex);
            }
        }

        public bool DeleteAttendance(int id)
        {
            try
            {
                var c = dbcontext.attendances.FirstOrDefault(x => x.AttendanceID == id);

                if (c == null)
                {
                    return false;
                }

                dbcontext.attendances.Remove(c);
                dbcontext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Attendance", ex);
            }
        }
    }
}
