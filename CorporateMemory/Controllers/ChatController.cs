using CorporateMemory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CorporateMemory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        // Chat servisimizi içeri alıyoruz
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // 1. React'ten gelecek JSON verisini tutacak şık bir Record (DTO) oluşturuyoruz
        public record AskQuestionRequest(string Question);

        // Route adını varsayalım ki Controller seviyesinde [Route("api/ai")] var.
        [HttpPost("ask")]
        // 2. Parametrelere DTO'yu ve URL'den gelecek organizationId'yi ekledik
        public async Task AskQuestion([FromQuery] Guid organizationId, [FromBody] AskQuestionRequest request, CancellationToken cancellationToken)
        {
            var question = request.Question;

            if (string.IsNullOrWhiteSpace(question))
            {
                Response.StatusCode = 400;
                await Response.WriteAsync("Soru boş olamaz.");
                return;
            }

            try
            {
                Response.Headers.Add("Content-Type", "text/event-stream");
                Response.Headers.Add("Cache-Control", "no-cache");
                Response.Headers.Add("Connection", "keep-alive");

                // 3. Artık organizationId'yi de servise gönderebiliriz (Servisin bunu kabul ediyorsa)
                // Eğer servisin şu an organizationId almıyorsa parametreden silebilirsin, ama mimari için alması en doğrusudur.
                var responseStream = _chatService.AskQuestionStreamAsync(question, cancellationToken);

                await foreach (var chunk in responseStream)
                {
                    var safeChunk = chunk.Replace("\n", "\\n");
                    await Response.WriteAsync($"data: {safeChunk}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Kullanıcı sohbetten ayrıldı, akış durduruldu.");
            }
            catch (Exception ex)
            {
                await Response.WriteAsync($"data: [HATA] {ex.Message}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }
    }

}