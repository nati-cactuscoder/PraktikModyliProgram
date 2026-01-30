using WebModl.Data;
using WebModl.Models;
using WebModl.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebModl.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _service;

        public ScheduleController(IScheduleService service)
        {
            _service = service;
        }

        /// <summary>
        /// Получить расписание для группы
        /// </summary>
        /// <param name="groupName">Название группы (например, ИС-12)</param>
        /// <param name="start">Начальная дата</param>
        /// <param name="end">Конечная дата</param>
        /// <returns>Расписание группы на указанный период</returns>
        [HttpGet("group/{groupName}")]
        public async Task<IActionResult> GetSchedule(
            [FromRoute] string groupName,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            var result = await _service.GetScheduleForGroup(groupName, start, end);
            return Ok(result);
        }
    }
}