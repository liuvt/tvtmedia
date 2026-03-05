using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TVTMedia.Data.FluentAPIs;
using TVTMedia.Data.Seeds;
using TVTMedia.Libraries.Models;

namespace TVTMedia.Data;

public partial class TVTMediaDBContext : IdentityDbContext<AppUser>
{
    public TVTMediaDBContext(DbContextOptions<TVTMediaDBContext> options) : base(options) { }

    // ===== E-commerce tables =====
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<DetailOrder> DetailOrders => Set<DetailOrder>();

    //Data seeding
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TVTMediaDBContext).Assembly);

        // Chạy ở program.cs hoặc qua migration
        //modelBuilder.SeedIdentityRoles();
    }

}

//Update tool: dotnet tool update --global dotnet-ef

//Create mirations: dotnet ef migrations add Init -o Data/Migrations
//Create database: dotnet ef database update

/* 
 * ///Publish project: 
dotnet publish -c Release --output ./Publish TVTMedia.csproj

 * ///Tailwind project: 
npx @tailwindcss/cli -i ./TVTMedia/TailwindImport/input.css -o ./TVTMedia/wwwroot/css/tailwindcss.css --watch 
*/

//dotnet publish -c Release --output ./Publish TVTMedia.csproj
/*
sudo systemctl restart tvtmedia
sudo systemctl status tvtmedia --no-pager
*/