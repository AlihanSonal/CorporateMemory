using CorporateMemory.Domain.Entities;
using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Repositories
{
    public interface IDocumentRepository
    {
        // Veritabanına yeni doküman ekler
        Task AddDocumentAsync(Document document, CancellationToken cancellationToken = default);

        // Vektör benzerliğine göre en yakın parçaları getirir (RAG için)
        Task<List<DocumentChunk>> GetNearestChunksAsync(Vector queryEmbedding, int limit, CancellationToken cancellationToken = default);

        // Gelecekte Mini-Jira'dan silinen dokümanları RAG'dan da silmek için
        Task DeleteDocumentAsync(Guid documentId, CancellationToken cancellationToken = default);
    }
}
