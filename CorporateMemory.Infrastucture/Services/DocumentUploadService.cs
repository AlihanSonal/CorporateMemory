using CorporateMemory.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateMemory.Contracts;
using MassTransit;

namespace CorporateMemory.Infrastucture.Services
{
    public class DocumentUploadService : IDocumentUploadedService
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ICurrentTenantService _tenantService;

        public DocumentUploadService(IPublishEndpoint publishEndpoint, ICurrentTenantService tenantService)
        {
            _publishEndpoint = publishEndpoint;
            _tenantService = tenantService;
        }

        public async Task<Guid> UploadAndQueueAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
        {
            // 1. Güvenlik Kontrolü
            //if (!_tenantService.TenantId.HasValue)
            //    throw new UnauthorizedAccessException("Organizasyon bilgisi bulunamadı.");

            // 2. Dosyayı Diske Kaydetme (İleride burası IStorageService gibi bir arayüzle AWS S3'e bağlanabilir)
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, $"{Guid.NewGuid()}_{fileName}");

            using (var fileStreamDestination = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStreamDestination, cancellationToken);
            }

            // 3. RabbitMQ'ya Mesaj Fırlatma
            var documentId = Guid.NewGuid();

            await _publishEndpoint.Publish<IDocumentUploadedEvent>(new
            {
                DocumentId = documentId,
                OrganizationId = _tenantService.TenantId.Value,
                FilePath = filePath,
                FileName = fileName,
                ContentType = contentType   
            }, cancellationToken);

            return documentId;
        }
    }
}
