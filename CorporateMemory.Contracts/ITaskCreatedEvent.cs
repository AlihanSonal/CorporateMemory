using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events
{
    public interface ITaskCreatedEvent
    {
        Guid TaskId { get; }
        Guid OrganizationId { get; }
        string Title { get; }
        string Description { get; }
    }

    // AI tarafına da record'u ekle ki deserialization (okuma) hatasız olsun
    public record TaskCreatedEvent : ITaskCreatedEvent
    {
        public Guid TaskId { get; init; }
        public Guid OrganizationId { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
    }

    // Yapay Zeka'nın "Benzer görevler buldum!" diyeceği mesajın sözleşmesi
    public interface ISimilarTasksDetectedEvent
    {
        Guid OriginalTaskId { get; }
        Guid OrganizationId { get; }
        List<Guid> SimilarTaskIds { get; } // Bulunan eski görevlerin ID'leri
    }

    public record SimilarTasksDetectedEvent : ISimilarTasksDetectedEvent
    {
        public Guid OriginalTaskId { get; init; }
        public Guid OrganizationId { get; init; }
        public List<Guid> SimilarTaskIds { get; init; } = new();
    }
}
