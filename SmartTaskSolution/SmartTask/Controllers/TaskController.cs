using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartTask.Application.Services;
using SmartTask.Domain.Entities;

namespace SmartTask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/task")]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TaskController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(string title)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            await _taskService.AddTask(title, userId);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            return Ok(await _taskService.GetTasks(userId));
        }
    }
}