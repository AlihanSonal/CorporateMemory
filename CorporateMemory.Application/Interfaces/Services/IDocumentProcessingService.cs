using CorporateMemory.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Services
{
    public interface IDocumentProcessingService
    {
        // CancellationToken eklemek asenkron iptal işlemleri için en iyi pratiktir
        Task ProcessDocumentAsync(IDocumentUploadedEvent message, CancellationToken cancellationToken = default);
    }
}
