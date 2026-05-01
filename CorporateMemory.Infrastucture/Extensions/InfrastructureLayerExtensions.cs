using CorporateMemory.Application.Interfaces.Repositories;
using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Infrastucture.Data;
using CorporateMemory.Infrastucture.Repositories;
using CorporateMemory.Infrastucture.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Extensions
{
    public static class InfrastructureLayerExtensions
    {
        public static IServiceCollection LoadInfrastructureLayerExtensions(this IServiceCollection services, IConfiguration configuration)
        {
            {
                services.AddScoped<ITaskVectorRepository, TaskVectorRepository>();
                services.AddScoped<IDocumentRepository,DocumentRepository> ();
                services.AddScoped<IChatService,ChatService> ();
                services.AddScoped<IDocumentUploadedService,DocumentUploadService> ();
                services.AddScoped<ICurrentTenantService,CurrentTenantService> ();
                services.AddScoped<ITaskService, TaskService> ();
                services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(
                     configuration.GetConnectionString("DefaultConnection"),
                   o => o.UseVector() // pgvector entegrasyonu!
    ));
                // Ticket özetleme servisimizi sisteme kaydediyoruz
                services.AddScoped<ITicketSummarizationService, TicketSummarizationService>();
                // Diğer servis kayıtlarının olduğu yere ekle
                services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
                
                return services;
            }

        }
    }

}
