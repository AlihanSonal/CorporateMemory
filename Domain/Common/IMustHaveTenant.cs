using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Domain.Common
{
    public interface IMustHaveTenant
    {
        Guid OrganizationId { get; set; }
    }
}
