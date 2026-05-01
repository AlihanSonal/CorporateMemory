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
    public class TaskVectorRepository : ITaskVectorRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskVectorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TaskVectorRecord record)
        {
            await _context.Set<TaskVectorRecord>().AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TaskVectorRecord>> GetSimilarVectorsAsync( Vector searchVector, double threshold, int limit)
        {
            // Benzerlik (Similarity) ile Uzaklık (Distance) terstir.
            // Benzerlik 0.80 ise, Uzaklık en fazla 0.20 (1 - 0.80) olmalıdır.
            var maxDistance = 1.0 - threshold;

            return await _context.Set<TaskVectorRecord>() // Güvenlik: Sadece kendi organizasyonu
                .Where(x => x.Embedding.CosineDistance(searchVector) <= maxDistance)
                .OrderBy(x => x.Embedding.CosineDistance(searchVector)) // En yakından en uzağa
                .Take(limit)
                .ToListAsync();
        }
    }
}
