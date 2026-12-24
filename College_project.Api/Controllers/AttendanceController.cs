using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using Microsoft.AspNetCore.Mvc;

namespace College_project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }

        [HttpGet]
        public IActionResult Getall()
        {
            var data = attendanceService.GetAttendances();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetByID(int id)
        {
            var data = attendanceService.GetAttendanceById(id);

            if (data == null)
            {
                return NotFound("Attendance not found");
            }

            return Ok(data);
        }

        [HttpPost]
        public IActionResult Add(AttendanceCreateDto attendance)
        {
            var data = attendanceService.InsertAttendance(attendance);
            return Ok(data);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, AttendanceCreateDto attendance)
        {
            var data = attendanceService.UpdateAttendance(id, attendance);

            if (data == null)
            {
                return NotFound("Attendance not found");
            }

            return Ok(data);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = attendanceService.DeleteAttendance(id);

            if (result)
            {
                return NotFound("Attendance not found");
            }

            return Ok("Attendance deleted successfully");
        }
    }
}