
using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using College_project.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace College_project.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbcontext dbcontext;

        public UserRepository(AppDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public List<User> Getuser()
        {
            //return dbcontext.Users.ToList();
            return dbcontext.Users
        .Include(x => x.Role)
        .ToList();
        }

        public User Getuserbyid(int id)
        {
            var b= dbcontext.Users.FirstOrDefault(x => x.Id == id);
            return b;
        }

        public int Insertuser(User user)
        {
            try
            {
                dbcontext.Users.Add(user);
                dbcontext.SaveChanges();

                return user.Id;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting User", ex);
            }
        }

        public User Updateuser(User user)
        {
            try
            {
                dbcontext.Users.Update(user);
                dbcontext.SaveChanges();

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating User", ex);
            }
        }

        public bool Deleteuser(int id)
        {
            try
            {
                var c = dbcontext.Users.FirstOrDefault(e => e.Id == id);

                if (c == null)
                {
                    return false;
                }

                dbcontext.Users.Remove(c);
                dbcontext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting User", ex);
            }
        }


        //userdetails//

        public List<UserDetails> GetAll()
        {
            return dbcontext.userDetails.ToList();
        }

        public UserDetails GetUserDetailsbyid(int id)
        {
            var a = dbcontext.userDetails.FirstOrDefault(x => x.Id == id);
            return a;
        }

        public int Insertuserdetails(UserDetails userdetails)
        {
            try
            {
                dbcontext.userDetails.Add(userdetails);
                dbcontext.SaveChanges();

                return userdetails.Id;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting UserDetails", ex);
            }
        }

        public UserDetails Updateuserdetails(UserDetails userdetails)
        {
            try
            {
                dbcontext.userDetails.Update(userdetails);
                dbcontext.SaveChanges();

                return userdetails;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating UserDetails", ex);
            }
        }

        public bool Deleteuserdetails(int id)
        {
            try
            {
                var c = dbcontext.userDetails.FirstOrDefault(x => x.Id == id);

                if (c == null)
                {
                    return false;
                }

                dbcontext.userDetails.Remove(c);
                dbcontext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting UserDetails", ex);
            }
        }
    }
}
