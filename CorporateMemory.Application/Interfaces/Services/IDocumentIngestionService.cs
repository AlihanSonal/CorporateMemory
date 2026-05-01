using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface IDocumentIngestionService
    {
        // Dışarıdan dosyayı (Stream olarak), adını ve tipini alıp işleyecek ve geriye kaydedilen dokümanın ID'sini dönecek.
        Task<Guid> ProcessPdfAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    }
}
