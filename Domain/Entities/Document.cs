
using CorporateMemory.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Domain.Entities
{
    public class Document : IMustHaveTenant
    {
        public Guid Id { get; set; } 
        public Guid OrganizationId {  get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // İlişki (Bir dokümanın birden fazla parçası olur)
        public ICollection<DocumentChunk> Chunks { get; set; } = new List<DocumentChunk>();
    }
}
