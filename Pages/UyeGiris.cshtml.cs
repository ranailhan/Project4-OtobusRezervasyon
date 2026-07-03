using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages
{
    public class UyeGirisModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Sifre { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Sifre))
            {
                ErrorMessage = "E-posta ve sifre bos birakilamaz.";
                return Page();
            }

            var yolcu = ValidateYolcu(Email, Sifre);

            if (yolcu != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, $"{yolcu.Ad} {yolcu.Soyad}"),
                    new Claim(ClaimTypes.Email, Email),
                    new Claim(ClaimTypes.Role, "Yolcu"),
                    new Claim(ClaimTypes.NameIdentifier, yolcu.ID.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToPage("/BiletAl");
            }

            ErrorMessage = "E-posta veya sifre hatali.";
            return Page();
        }

        private Yolcu? ValidateYolcu(string email, string password)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = @"
                        SELECT k.YolcuID, y.Ad, y.Soyad, y.TC, y.Telefon 
                        FROM Kullanicilar k
                        INNER JOIN Yolcular y ON k.YolcuID = y.ID
                        WHERE k.KullaniciAdi = @email AND k.Sifre = @password AND k.Rol = 'Yolcu'";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Yolcu
                                {
                                    ID = reader.GetInt32(0),
                                    Ad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    Soyad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    TC = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    Telefon = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    Email = email
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Sistem hatasi: {ex.Message}";
            }
            return null;
        }
    }
}
