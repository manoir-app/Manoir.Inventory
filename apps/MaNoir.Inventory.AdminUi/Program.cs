using Microsoft.AspNetCore.Builder;
using MaNoir.Core.AdminUi.Hosting;
using MaNoir.Inventory.Api;

namespace MaNoir.Inventory.AdminUi;

public static class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.AddMaNoirAdminUiHosting();
        builder.AddMaNoirDomainAuthentication();
        InventoryApiModule.ConfigureBuilder(builder);

        WebApplication app = builder.Build();
        app.UseMaNoirAdminUiHosting();
        app.UseMaNoirDomainAuthentication();
        InventoryApiModule.ConfigureApplication(app);

        app.Run();
    }
}
