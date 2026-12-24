using College_project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Interfacies.IRepositories
{
 public interface IUserRepository
    {
        List<User> Getuser();
        User Getuserbyid(int id);
        int Insertuser(User user);
        User Updateuser(User user);
        bool Deleteuser(int id);

        // UserDetails operations are handled through the same repository.

        List<UserDetails> GetAll();
        UserDetails GetUserDetailsbyid(int id);
        int Insertuserdetails(UserDetails userdetails);
        UserDetails Updateuserdetails(UserDetails userdetails);
        bool Deleteuserdetails(int id);
    }
}
