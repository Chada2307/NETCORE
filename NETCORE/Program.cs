using Castle.Core.Configuration;
using Microsoft.EntityFrameworkCore;
using NETCORE.DataContext;
using NETCORE.EFModels;
using System.Text.RegularExpressions;
using Serilog;


var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log.txt")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddRazorPages();
builder.Services.AddControllers().AddJsonOptions(x =>
x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();
builder.Services.AddDbContext<CoreStudentsContext>(options => options
    .UseLazyLoadingProxies()
    .UseSqlServer(builder.Configuration.GetConnectionString("CoreStudentsContext")));


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<CoreStudentsContext>();
        context.Database.EnsureCreated();

        if (!context.Group.Any())
        {
            var g1 = new NETCORE.EFModels.Group { Name = "GRUPA 1" };
            var g2 = new NETCORE.EFModels.Group { Name = "GRUPA 2" };

            context.Group.AddRange(g1, g2);
            context.SaveChanges();

            var students = new List<Student>
            {
                new Student { FirstName = "Jan", LastName = "Kowalski", Age = 21, GroupId = g1.GroupId },
                new Student { FirstName = "Anna", LastName = "Nowak", Age = 32, GroupId = g1.GroupId },
                new Student { FirstName = "Piotr", LastName = "Zieliński", Age = 23, GroupId = g2.GroupId },
                new Student { FirstName = "Maria", LastName = "Woźniak", Age = 20, GroupId = g2.GroupId },
                new Student { FirstName = "Krzysztof", LastName = "Mazur", Age = 21, GroupId = g2.GroupId }
            };

            context.Student.AddRange(students);
            context.SaveChanges();
        }
    }
    catch (Exception e)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(e, "blad podczas tworzenia bazy");
    }
}




if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
