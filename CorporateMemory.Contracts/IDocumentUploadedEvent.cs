using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Contracts
{
    public interface IDocumentUploadedEvent
    {
        Guid DocumentId { get; set; }
        Guid OrganizationId { get; set; } // Multi-tenant için şart!
        string FilePath { get; set; }     // İşçinin dosyayı nerede bulacağı
        string FileName { get; set; }
        string ContentType { get; set; }
    }
}
