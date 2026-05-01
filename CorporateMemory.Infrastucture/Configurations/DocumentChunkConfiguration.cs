using CorporateMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Configurations
{
    public class DocumentChunkConfiguration : IEntityTypeConfiguration<DocumentChunk>
    {
        public void Configure(EntityTypeBuilder<DocumentChunk> builder)
        {
            // Document - Chunk İlişkisi (1-N)
            builder.
            
                // Vektör sütununu belirtiyoruz. OpenAI text-embedding-3-small/ada-002 boyutu 1536'dır.
                Property(e => e.Embedding)
                      .HasColumnType("vector(768)");

                // Vektör aramalarını hızlandırmak için HNSW veya IVFFlat index ekleyebiliriz
                // EF Core 8+ ile index oluşturma (HNSW indexi RAG için çok performanslıdır)
                builder.HasIndex(e => e.Embedding)
                      .HasMethod("hnsw")
                      .HasOperators("vector_cosine_ops"); // Kosinüs benzerliği için
            
        }
    }
}
