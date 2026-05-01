using CorporateMemory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CorporateMemory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentUploadedService _documentUploadService;

        // Servisimizi Constructor (Yapıcı Metot) üzerinden içeri alıyoruz
        public DocumentController(IDocumentUploadedService documentUploadService)
        {
            _documentUploadService = documentUploadService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadPdf(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Geçersiz dosya.");

            try
            {
                // IFormFile'ı Stream'e çevirip içeri (Servise) yolluyoruz
                using var stream = file.OpenReadStream();

                var documentId = await _documentUploadService.UploadAndQueueAsync(
                    stream,
                    file.FileName,
                    file.ContentType,
                    cancellationToken);

                return Accepted(new
                {
                    Message = "Dokümanınız başarıyla sıraya alındı, arka planda işleniyor.",
                    DocumentId = documentId
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İşlem sırasında bir hata oluştu: {ex.Message}");
            }
        }
    }
}
