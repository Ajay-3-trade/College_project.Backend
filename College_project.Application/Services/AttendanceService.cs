using AutoMapper;
using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IMapper mapper;
        private readonly IAttendanceRepository attendanceRepository;
        private readonly IUserRepository userRepository;

        public AttendanceService(IMapper mapper,IAttendanceRepository attendanceRepository,IUserRepository userRepository)
        {
            this.mapper = mapper;
            this.attendanceRepository = attendanceRepository;
            this.userRepository = userRepository;
        }
        public List<AttendanceResponseDto> GetAttendances()
        {
            var data=attendanceRepository.GetAttendances();
            return mapper.Map<List<AttendanceResponseDto>>(data);
        }
        public AttendanceResponseDto GetAttendanceById(int id)
        {
           var data=attendanceRepository.GetAttendanceById(id);
            return mapper.Map<AttendanceResponseDto>(data);
        }
        public int InsertAttendance(AttendanceCreateDto dto)
        {
         var user=userRepository.Getuserbyid(dto.UserID);
            if(user == null)
            {
                return 0;
            }
            var faculty=userRepository.Getuserbyid(dto.RecordedBy);
            if(faculty == null)
            {
                return 0;
            }
            var attendence = mapper.Map<Attendance>(dto);
            var result = attendanceRepository.InsertAttendance(attendence);
            return result;
        }
        public AttendanceResponseDto UpdateAttendance(int id, AttendanceCreateDto dto)
        {
            var data = attendanceRepository.GetAttendanceById(id);

            if (data == null)
            {
                return null;
            }

            mapper.Map(dto, data);

            attendanceRepository.UpdateAttendance(data);

            return mapper.Map<AttendanceResponseDto>(data);
        }

        public bool DeleteAttendance(int id)
        {
            var attendance = attendanceRepository.GetAttendanceById(id);

            if (attendance == null)
            {
                return false;
            }

            attendanceRepository.DeleteAttendance(id);

            return true;
        }

     

       

      

      
    }
}
