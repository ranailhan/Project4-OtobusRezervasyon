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
    public class UyeKayitModel : PageModel
    {
        [BindProperty]
        public Yolcu Yolcu { get; set; } = new Yolcu();

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Yolcu.Email) || string.IsNullOrEmpty(Yolcu.Sifre) ||
                string.IsNullOrEmpty(Yolcu.Ad) || string.IsNullOrEmpty(Yolcu.Soyad) ||
                string.IsNullOrEmpty(Yolcu.TC) || string.IsNullOrEmpty(Yolcu.Telefon))
            {
                ErrorMessage = "Lütfen tüm alanlari doldurunuz.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // 1. E-posta kontrolü (Kullanicilar tablosunda)
                    string checkEmailSql = "SELECT COUNT(1) FROM Kullanicilar WHERE KullaniciAdi = @email";
                    using (SqlCommand cmd = new SqlCommand(checkEmailSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@email", Yolcu.Email);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            ErrorMessage = "Bu E-posta adresiyle kayitli bir hesap zaten var.";
                            return Page();
                        }
                    }

                    int yolcuId = 0;

                    // 2. TC kontrolü (Yolcular tablosunda)
                    string checkTCSql = "SELECT ID FROM Yolcular WHERE TC = @tc";
                    using (SqlCommand cmd = new SqlCommand(checkTCSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@tc", Yolcu.TC);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            yolcuId = Convert.ToInt32(result);

                            // Bu yolcuya ait bir kullanici kaydi var mi kontrol edelim
                            string checkLinkedSql = "SELECT COUNT(1) FROM Kullanicilar WHERE YolcuID = @yolcuId";
                            using (SqlCommand cmdLinked = new SqlCommand(checkLinkedSql, connection))
                            {
                                cmdLinked.Parameters.AddWithValue("@yolcuId", yolcuId);
                                int linkedCount = Convert.ToInt32(cmdLinked.ExecuteScalar());
                                if (linkedCount > 0)
                                {
                                    ErrorMessage = "Bu T.C. Kimlik Numarasiyla kayitli bir hesap zaten var.";
                                    return Page();
                                }
                            }
                        }
                    }

                    // 3. Yolcu kaydi olusturma (Eger TC ile eslesen yolcu yoksa)
                    if (yolcuId == 0)
                    {
                        string insertYolcuSql = @"
                            INSERT INTO Yolcular (Ad, Soyad, TC, Telefon) 
                            OUTPUT INSERTED.ID
                            VALUES (@ad, @soyad, @tc, @telefon)";

                        using (SqlCommand command = new SqlCommand(insertYolcuSql, connection))
                        {
                            command.Parameters.AddWithValue("@ad", Yolcu.Ad);
                            command.Parameters.AddWithValue("@soyad", Yolcu.Soyad);
                            command.Parameters.AddWithValue("@tc", Yolcu.TC);
                            command.Parameters.AddWithValue("@telefon", Yolcu.Telefon);

                            yolcuId = (int)command.ExecuteScalar();
                        }
                    }

                    // 4. Kullanici kaydi olusturma
                    string insertUserSql = @"
                        INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol, YolcuID) 
                        VALUES (@username, @password, 'Yolcu', @yolcuId)";

                    using (SqlCommand command = new SqlCommand(insertUserSql, connection))
                    {
                        command.Parameters.AddWithValue("@username", Yolcu.Email);
                        command.Parameters.AddWithValue("@password", Yolcu.Sifre);
                        command.Parameters.AddWithValue("@yolcuId", yolcuId);

                        command.ExecuteNonQuery();
                    }

                    // Otomatik Giris Yap
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, $"{Yolcu.Ad} {Yolcu.Soyad}"),
                        new Claim(ClaimTypes.Email, Yolcu.Email),
                        new Claim(ClaimTypes.Role, "Yolcu"),
                        new Claim(ClaimTypes.NameIdentifier, yolcuId.ToString())
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return RedirectToPage("/BiletAl");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kayit sirasinda bir hata olustu: {ex.Message}";
                return Page();
            }
        }
    }
}
