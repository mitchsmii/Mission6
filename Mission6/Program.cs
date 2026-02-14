using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mission6.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<FormContext>(options =>
{
    options.UseSqlite(builder.Configuration["ConnectionStrings:FormConnection"]);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Ensure database is created and seed with 3 movies if empty (assignment requirement)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FormContext>();
    db.Database.EnsureCreated();
    if (!db.Form.Any())
    {
        db.Form.AddRange(
            new Form { Category = "Action/Adventure", Title = "The Dark Knight", Year = 2008, Director = "Christopher Nolan", Rating = "PG-13" },
            new Form { Category = "Drama", Title = "Shawshank Redemption", Year = 1994, Director = "Frank Darabont", Rating = "R" },
            new Form { Category = "Sci-Fi", Title = "Inception", Year = 2010, Director = "Christopher Nolan", Rating = "PG-13" }
        );
        db.SaveChanges();
    }
}

app.Run();