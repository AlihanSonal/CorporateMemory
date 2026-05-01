using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Application.Interfaces.Repositories
{
    using CorporateMemory.Domain.Entities;
    using Pgvector;

    public interface ITaskVectorRepository
    {
        Task AddAsync(TaskVectorRecord record);
        Task<List<TaskVectorRecord>> GetSimilarVectorsAsync( Vector searchVector, double threshold, int limit);
    }
}
