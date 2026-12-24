using College_project.Application.Dtos;
using College_project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Application.Interfacies.IServices
{
   public interface IRoleService
    {
        List<RoleDto> GetRoles();
        RoleDto Getrolebyid(int id);
        int InsertRole( RoleDto dto);
        RoleDto Updaterole( int id,RoleDto dto);
        bool DeleteRole(int id);

    }
}
