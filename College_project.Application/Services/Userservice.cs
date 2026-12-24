using AutoMapper;
using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace College_project.Application.Services
{
    public class Userservice : IUserService
    {
        private readonly IMapper mapper;
        private readonly IUserRepository userRepository;

        public Userservice( IMapper mapper,IUserRepository userRepository)
        {
            this.mapper = mapper;
            this.userRepository = userRepository;
        }
        public bool Deleteuser(int id)
        {
            var data = userRepository.Deleteuser(id);
            return true;
        }

        public List<UserResponseDto> Getuser()
        {
            var data = userRepository.Getuser();
            return mapper.Map<List<UserResponseDto>>(data);
        }

        public UserResponseDto Getuserbyid(int id)
        {
            var data = userRepository.Getuserbyid(id);
            return mapper.Map<UserResponseDto>(data);
        }

        public int Insertuser(UserCreateDto dto)
        {
            var data = mapper.Map<User>(dto);
            return userRepository.Insertuser(data);
        }

        public UserResponseDto Login(UserLoginDto dto)
        {
            var data = userRepository.Getuser();

            var user = data.FirstOrDefault(x =>
                x.UserName == dto.UserName &&
                x.Password == dto.Password);

            if (user == null)
            {
                return null;
            }

            return mapper.Map<UserResponseDto>(user);
        }

        public UserResponseDto Updateuser(int id, UserCreateDto dto)
        {
            var data = userRepository.Getuserbyid(id);

            if (data == null)
                return null;

            mapper.Map(dto, data);

            var result = userRepository.Updateuser(data);

            return mapper.Map<UserResponseDto>(result);
        }



        //userdetail

        public bool Deleteuserdetails(int id)
        {
            var data = userRepository.Deleteuserdetails(id);
            return (data);
        }

        public List<UserDetailsDto> GetAll()
        {
            var data = userRepository.GetAll();
            return mapper.Map<List<UserDetailsDto>>(data);
        }

        public UserDetailsDto GetUserDetailsbyid(int id)
        {
            var data = userRepository.GetUserDetailsbyid(id);
            return mapper.Map<UserDetailsDto>(data);
        }

        public int Insertuserdetails(UserDetailsDto dto)
        {
            var data = mapper.Map<UserDetails>(dto);
            return userRepository.Insertuserdetails(data);
        }

        public UserDetailsDto Updateuserdetails(int id, UserDetailsDto dto)
        {
            var data = userRepository.GetUserDetailsbyid(id);
            if (data == null)
            {
                return null;
            }
            mapper.Map(dto, data);
            var result = userRepository.Updateuserdetails(data);
            return mapper.Map<UserDetailsDto>(result);

        }
    }
}
