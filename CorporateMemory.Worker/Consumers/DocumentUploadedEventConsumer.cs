using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Contracts;
using CorporateMemory.Domain.Entities;
using CorporateMemory.Infrastucture.Services;
using MassTransit;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Worker.Consumers
{
    public class DocumentUploadedEventConsumer : IConsumer<IDocumentUploadedEvent>
    {
        private readonly ICurrentTenantService _tenantService;
        private readonly IDocumentProcessingService _documentProcessingService;

        public DocumentUploadedEventConsumer(
            ICurrentTenantService tenantService,IDocumentProcessingService documentProcessingService )
        {
            _tenantService = tenantService;
            _documentProcessingService = documentProcessingService;
        }

        public async Task Consume(ConsumeContext<IDocumentUploadedEvent> context)
        {

            // BU SATIRI EKLE: Mesaj içeri girdi mi görelim!
            Console.WriteLine($"\n[YENİ GÖREV] RabbitMQ'dan mesaj geldi! Dosya: {context.Message.FileName}\n");
            var message = context.Message;

            // ÇOK KRİTİK: Worker'da HTTP isteği olmadığı için Middleware çalışmaz.
            // Kimliği (TenantId) mesajdan alıp kasamıza manuel koyuyoruz ki DbContext veriyi kaydederken kime ait olduğunu bilsin!
            _tenantService.TenantId = message.OrganizationId;

            try
            {

                // Bütün ağır işi ve mantığı Servis'e devrediyoruz!
                await _documentProcessingService.ProcessDocumentAsync(message, context.CancellationToken);
                // İşlem bitti! Mesaj RabbitMQ'dan başarıyla silinecek.
                Console.WriteLine($"[BAŞARILI] Doküman işlendi: {message.FileName} (Tenant: {message.OrganizationId})");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n================= KRİTİK HATA =================");
                Console.WriteLine($"[HATA] Doküman işlenemedi!");
                Console.WriteLine($"Genel Hata: {ex.Message}");
                Console.WriteLine($"Asıl Sebep (Inner Exception): {ex.InnerException?.Message}");
                Console.WriteLine("===============================================\n");
                throw;
            }
        }
    }
}