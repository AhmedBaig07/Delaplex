using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Delaplex.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DelaplexContext>(options =>
   options.UseSqlServer(builder.Configuration.GetConnectionString("DelaplexContext") ?? throw new InvalidOperationException("Connection string 'DelaplexContext' not found.")));

// Add services to the container.  
builder.Services.AddMvc();

var app = builder.Build();

// Configure the HTTP request pipeline.  
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.  
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
   name: "default",
   pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
