using CorporateMemory.Application.DTO_s;
using CorporateMemory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CorporateMemory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SummarizationController : ControllerBase
    {
        private readonly ITicketSummarizationService _summarizationService;

        public SummarizationController(ITicketSummarizationService summarizationService)
        {
            _summarizationService = summarizationService;
        }

        [HttpPost("ticket")]
        public async Task<IActionResult> SummarizeTicket([FromBody] TicketSummaryRequest request, CancellationToken cancellationToken)
        {
            // Daha sağlam bir doğrulama
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
                return BadRequest("Görevin başlığı ve açıklaması boş olamaz.");

            try
            {
                var summary = await _summarizationService.SummarizeTicketAsync(request, cancellationToken);
                return Ok(new { Summary = summary });
            }
            catch (Exception ex)
            {
                // İleride buraya ILogger eklenebilir
                return StatusCode(500, $"Özetleme sırasında yapay zeka servisinde bir hata oluştu: {ex.Message}");
            }
        }
    }
}
