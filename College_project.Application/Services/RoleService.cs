using AutoMapper;
using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using College_project.Domain.Entities;
using College_project.Domain.Interfacies.IRepositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace College_project.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IMapper mapper;
        private readonly IRoleRepository roleRepository;

        public RoleService(IMapper mapper,IRoleRepository roleRepository)
        {
            this.mapper = mapper;
            this.roleRepository = roleRepository;
        }
        public bool DeleteRole(int id)
        {
           var data=roleRepository.DeleteRole(id);
            return true;
        }

        public RoleDto Getrolebyid(int id)
        {
            var data=roleRepository.Getrolebyid(id);
            return mapper.Map<RoleDto>(data);

        }

        public List<RoleDto> GetRoles()
        {
            var data=roleRepository.GetRoles();
            return mapper.Map<List<RoleDto>>(data);
        }

        public int InsertRole(RoleDto dto)
        {
            var data = mapper.Map<Role>(dto);
            return roleRepository.InsertRole(data);
        }

        public RoleDto Updaterole(int id, RoleDto dto)
        {
            var data = roleRepository.Getrolebyid(id);
            if (data == null)
                return null;
            data.RoleName = dto.RoleName;
            data.Description = dto.Description;
            roleRepository.Updaterole(data);
            return mapper.Map<RoleDto>(data);
        }
    }
}
