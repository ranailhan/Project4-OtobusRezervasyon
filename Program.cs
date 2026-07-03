using Microsoft.AspNetCore.Authentication.Cookies;
using OtobusRezervasyon.Models;
using QuestPDF.Infrastructure;

namespace OtobusRezervasyon
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages(options =>
            {
                options.Conventions.AuthorizePage("/Index", "AdminOnly");
                options.Conventions.AuthorizeFolder("/Otobusler", "AdminOnly");
                options.Conventions.AuthorizeFolder("/Soforler", "AdminOnly");
                options.Conventions.AuthorizeFolder("/Yolcular", "AdminOnly");
                options.Conventions.AuthorizeFolder("/Rezervasyonlar", "AdminOnly");
                options.Conventions.AuthorizeFolder("/Raporlar", "AdminOnly");
                options.Conventions.AuthorizePage("/Biletlerim", "YolcuOnly");
                options.Conventions.AllowAnonymousToPage("/Login");
                options.Conventions.AllowAnonymousToPage("/Logout");
                options.Conventions.AllowAnonymousToPage("/UyeGiris");
                options.Conventions.AllowAnonymousToPage("/UyeKayit");
                options.Conventions.AllowAnonymousToPage("/BiletAl");
                options.Conventions.AllowAnonymousToPage("/BiletSonuc");
            });

            // Add Authorization Policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("YolcuOnly", policy => policy.RequireRole("Yolcu"));
            });
            
            // Add Cookie Authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/UyeGiris"; // Varsayılan giriş sayfası üye girişidir
                    options.AccessDeniedPath = "/Error";
                });

            // Set Connection String from appsettings.json
            var connString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrEmpty(connString))
            {
                DatabaseHelper.ConnectionString = connString;
            }

            var app = builder.Build();

            // Run database initialization
            DatabaseHelper.InitializeDatabase();

            // Set QuestPDF License
            QuestPDF.Settings.License = LicenseType.Community;

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
