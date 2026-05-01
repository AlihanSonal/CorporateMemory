using CorporateMemory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CorporateMemory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService) 
        {
            _taskService = taskService;
        }

        [HttpGet("similar-tasks")]
        public async Task<IActionResult> GetSimilarTasks([FromQuery] string text, [FromQuery] Guid organizationId)
        {
            if (string.IsNullOrWhiteSpace(text))
                return BadRequest("Arama metni boş olamaz.");

            var similarTaskIds = await _taskService.GetSimiliarTaskIds(text);

            return Ok(similarTaskIds);
        }
    }
}
