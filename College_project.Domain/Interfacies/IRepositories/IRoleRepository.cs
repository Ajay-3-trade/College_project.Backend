using College_project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Domain.Interfacies.IRepositories
{
    public interface IRoleRepository
    {
        List<Role> GetRoles();
        Role Getrolebyid(int id);
        int InsertRole(Role role);
        Role Updaterole(Role role);
        bool DeleteRole(int id);

       

    }
}
