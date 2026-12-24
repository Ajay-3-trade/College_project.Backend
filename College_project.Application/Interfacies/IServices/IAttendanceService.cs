using College_project.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Interfacies.IServices
{
  public interface IAttendanceService
    {
        List<AttendanceResponseDto> GetAttendances();

        AttendanceResponseDto GetAttendanceById(int id);

        int InsertAttendance(AttendanceCreateDto dto);

        AttendanceResponseDto UpdateAttendance(int id, AttendanceCreateDto dto);

        bool DeleteAttendance(int id);
    }
}
