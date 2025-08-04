using ClubeDaLeitura.WebApp.Models;

namespace ClubeLeitura_WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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

            RepositorioCliente.CadastrarCliente(new Cliente("Peter Parker", "Tio Ben", 123));
            RepositorioCliente.CadastrarCliente(new Cliente("Bruce Wayne", "Thomas Wayne", 123));

            app.UseDeveloperExceptionPage();
            app.Run();
        }
    }
}
