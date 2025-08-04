using Microsoft.AspNetCore.Mvc;
using ApiService.Models;

namespace ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly Services.SchedulerGrpcClient _grpcClient;

        public TaskController()
        {
            _grpcClient = new Services.SchedulerGrpcClient("http://localhost:5001");
        }

        [HttpPost("schedule/{id}")]
        public IActionResult ScheduleTask(int id)
        {
            _ = _grpcClient.UpdateTaskRunningAsync(id, true);
            return Accepted(new { message = "Schedule task request sent." });
        }

        [HttpPost("unschedule/{id}")]
        public IActionResult UnscheduleTask(int id)
        {
            _ = _grpcClient.UpdateTaskRunningAsync(id, false);
            return Accepted(new { message = "Unschedule task request sent." });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var reply = await _grpcClient.DeleteTaskAsync(id);
            if (reply.Success)
                return Ok(new { message = reply.Message, task = reply.Task });
            return NotFound(new { message = reply.Message });
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] TaskModel task)
        {
            var reply = await _grpcClient.AddTaskReplyAsync(task.Id, task.IsRunning);
            try
            {
                if (reply.Success)
                    return Ok(new { message = reply.Message, task = reply.Task });
                return StatusCode(500, new { message = reply.Message, task = reply.Task });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}", task = reply?.Task });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var reply = await _grpcClient.GetAllTasksAsync();
            return Ok(reply.Tasks);
        }

        [HttpGet("running")]
        public async Task<IActionResult> GetRunningTasks()
        {
            var reply = await _grpcClient.GetAllTasksAsync();
            var runningTasks = reply.Tasks.Where(t => t.IsRunning).ToList();
            return Ok(runningTasks);
        }

        [HttpGet("runningv2")]
        public async Task<IActionResult> GetRunningTasksV2()
        {
            var reply = await _grpcClient.GetRunningTasksV2Async();
            return Ok(reply.Tasks);
        }
    }
}
