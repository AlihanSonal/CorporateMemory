using CorporateMemory.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Services
{
    public class CurrentTenantService : ICurrentTenantService
    {
        public Guid? TenantId { get; set; }
    }
}
