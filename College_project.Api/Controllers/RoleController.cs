using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using College_project.Application.Services;
using College_project.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace College_project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService roleService;

        public RoleController(IRoleService roleService)
        {
            this.roleService = roleService;
        }

        [HttpGet]

        public IActionResult Getall()
        {
            var data=roleService.GetRoles();
            return Ok(data);    
        }
        [HttpGet("{id}")]
        public IActionResult GetByID(int id)
        {
            var data=roleService.Getrolebyid(id);
            return Ok(data);
        }
        [HttpPost]
        public IActionResult Add(RoleDto role)
        {
            var data = roleService.InsertRole(role);
            return Ok(data);
        }
        [HttpPut("{id}")]
        public IActionResult update(int id,RoleDto role) 
        {
            try
            {
                var data = roleService.Updaterole(id, role);
                if (data == null)
                {
                    return NotFound("Role not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = roleService.DeleteRole(id);
                if (result)
                {
                    return NotFound("Role not found");
                }

                return Ok("Role deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
    }

