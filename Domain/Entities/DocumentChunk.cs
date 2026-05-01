using Pgvector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CorporateMemory.Domain.Entities
{
    public class DocumentChunk
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public string TextContent { get; set; } = string.Empty; // Parçalanmış asıl metin
        public int ChunkIndex { get; set; } // Parçanın doküman içindeki sırası

        // İşte yapay zekanın anlayacağı vektör karşılığı! 
        // (OpenAI için genellikle 1536 boyutlu bir vektördür)
        public Vector? Embedding { get; set; }

        public Document Document { get; set; } = null!;
    }
}
