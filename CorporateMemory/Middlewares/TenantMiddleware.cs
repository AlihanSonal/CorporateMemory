using CorporateMemory.Application.Interfaces.Services;

namespace CorporateMemory.API.Middlewares
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private const string TenantHeaderName = "X-Organization-Id"; // Mini-Jira bu header ile istek atacak

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ICurrentTenantService currentTenantService)
        {
            // Header'dan ID'yi oku
            if (context.Request.Headers.TryGetValue(TenantHeaderName, out var tenantIdVal) && Guid.TryParse(tenantIdVal, out var tenantId))
            {


                // Scoped servise (kasaya) değeri ata. Bu istek bitene kadar herkes buradan okuyacak!
                currentTenantService.TenantId = tenantId;
            }
            else
            {
                currentTenantService.TenantId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6");
            }
            

            await _next(context);
        }
    }
}
