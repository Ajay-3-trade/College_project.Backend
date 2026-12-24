using College_project.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Interfacies.IServices
{
   public interface IUserService
    {
        List<UserResponseDto> Getuser();
        UserResponseDto Getuserbyid(int id);
        int Insertuser(UserCreateDto dto);
        UserResponseDto Updateuser(int id, UserCreateDto dto);
        bool Deleteuser(int id);
        UserResponseDto Login(UserLoginDto dto);

        //userdetails

        List<UserDetailsDto> GetAll();
        UserDetailsDto GetUserDetailsbyid(int id);
        int Insertuserdetails(UserDetailsDto dto);
        UserDetailsDto Updateuserdetails(int id, UserDetailsDto dto);
        bool Deleteuserdetails(int id);
    }
}
