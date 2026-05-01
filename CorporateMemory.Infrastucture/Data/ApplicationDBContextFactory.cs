using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateMemory.Infrastucture.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // DİKKAT: Buraya kendi yerel PostgreSQL bağlantı metnini yaz!
            // Örnek: "Host=localhost;Database=CorporateMemoryDb;Username=postgres;Password=sifren"
            var connectionString = "Host=localhost;Database=CorporateMemoryDb;Username=admin;Password=secretpassword";

            optionsBuilder.UseNpgsql(connectionString, o => o.UseVector());

            // Sihirli dokunuş: Migration sırasında (Design-Time) TenantService'e ihtiyacımız yok.
            // Bu yüzden oraya "null" göndererek EF Core'u rahatlatıyoruz.
            return new ApplicationDbContext(optionsBuilder.Options, null!);
        }
    }
}
