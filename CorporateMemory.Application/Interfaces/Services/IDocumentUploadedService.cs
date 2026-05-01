using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface IDocumentUploadedService
    {
        // Yükleme ve sıraya alma işini yapar, geriye oluşturulan belgenin ID'sini döner
        Task<Guid> UploadAndQueueAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    }
}
