using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Domain.Entities
{
    public class TaskVectorRecord 
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; } // Mini-Jira'daki asıl görevin ID'si
        public Guid OrganizationId { get; set; } // Güvenlik kilidi
        public Vector Embedding { get; set; } // Yapay zeka haritası
    }
}
