using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using College_project.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbcontext dbcontext;

        public RoleRepository( AppDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public List<Role> GetRoles()
        {
            return dbcontext.Roles.ToList();

        }
        public Role Getrolebyid(int id)
        {

            var a= dbcontext.Roles.FirstOrDefault(x=>x.RoleID==id);
            return a;
        }
        public int InsertRole(Role role)
        {
            try
            {
                dbcontext.Roles.Add(role);
                dbcontext.SaveChanges();

                return role.RoleID;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting Role", ex);
            }
        }
        public Role Updaterole(Role role)
        {
            try
            {
                dbcontext.Roles.Update(role);
                dbcontext.SaveChanges();

                return role;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating Role", ex);
            }
        }
        public bool DeleteRole(int id)
        {
            try
            {
                var c = dbcontext.Roles.FirstOrDefault(e => e.RoleID == id);

                if (c == null)
                {
                    return false;
                }

                dbcontext.Roles.Remove(c);
                dbcontext.SaveChanges();

                return true;
            }
            catch (Exception ex )
            {
                throw new Exception("Error deleting Role", ex);
            }

        }

      

      

       

      
    }
}
