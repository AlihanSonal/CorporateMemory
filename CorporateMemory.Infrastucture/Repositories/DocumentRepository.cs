using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Domain.Entities;
using CorporateMemory.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        // DbContext SADECE burada yaşar!
        public DocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddDocumentAsync(Document document, CancellationToken cancellationToken = default)
        {
            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<DocumentChunk>> GetNearestChunksAsync(Vector queryEmbedding, int limit, CancellationToken cancellationToken = default)
        {
            return await _context.DocumentChunks
                .OrderBy(c => c.Embedding!.CosineDistance(queryEmbedding))
                .Take(limit)
                .Include(c => c.Document)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteDocumentAsync(Guid documentId, CancellationToken cancellationToken = default)
        {
            var document = await _context.Documents.FindAsync(new object[] { documentId }, cancellationToken);
            if (document != null)
            {
                _context.Documents.Remove(document);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
