using AutoMapper;
using College_project.Application.Dtos;
using College_project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Mappings
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // User Mapping
            CreateMap<UserCreateDto, User>();
            CreateMap<User, UserResponseDto>()
           .ForMember(dest => dest.RoleName,
           opt => opt.MapFrom(src => src.Role.RoleName));

            // UserDetails Mapping
            CreateMap<UserCreateDto, UserDetails>();
            CreateMap<UserDetails, UserDetailsDto>();

            // Role Mapping
            CreateMap<RoleDto, Role>();
            CreateMap<Role, RoleDto>();

            // Attendance Mapping
            CreateMap<AttendanceCreateDto, Attendance>();
            CreateMap<Attendance, AttendanceResponseDto>();
        }
    }
}
