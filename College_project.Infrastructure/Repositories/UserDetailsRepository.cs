
//using College_project.Domain.Entities;
//using College_project.Domain.Interfacies.IRepositories;
//using College_project.Infrastructure.Data;
//using System;
//using System.Collections.Generic;


//namespace College_project.Infrastructure.Repositories
//{
//    public class UserDetailsRepository : IUserDetailsRepository
//    {
//        private readonly AppDbcontext dbcontext;

//        public UserDetailsRepository(AppDbcontext dbcontext)
//        {
//            this.dbcontext = dbcontext;
//        }

//        public List<UserDetails> GetAll()
//        {
//            return dbcontext.userDetails.ToList();
//        }

//        public UserDetails GetUserDetailsbyid(int id)
//        {
//            var a = dbcontext.userDetails.FirstOrDefault(x => x.Id == id);
//            return a;
//        }

//        public int Insertuserdetails(UserDetails userdetails)
//        {
//            try
//            {
//                dbcontext.userDetails.Add(userdetails);
//                dbcontext.SaveChanges();

//                return userdetails.Id;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error inserting UserDetails", ex);
//            }
//        }

//        public UserDetails Updateuserdetails(UserDetails userdetails)
//        {
//            try
//            {
//                dbcontext.userDetails.Update(userdetails);
//                dbcontext.SaveChanges();

//                return userdetails;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error updating UserDetails", ex);
//            }
//        }

//        public bool Deleteuserdetails(int id)
//        {
//            try
//            {
//                var c = dbcontext.userDetails.FirstOrDefault(x => x.Id == id);

//                if (c == null)
//                {
//                    return false;
//                }

//                dbcontext.userDetails.Remove(c);
//                dbcontext.SaveChanges();

//                return true;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error deleting UserDetails", ex);
//            }
//        }
//    }
//}
