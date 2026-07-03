using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Yolcular
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Yolcu Yolcu { get; set; } = new Yolcu();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Yolcular (Ad, Soyad, TC, Telefon) VALUES (@ad, @soyad, @tc, @telefon)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ad", Yolcu.Ad ?? "");
                        command.Parameters.AddWithValue("@soyad", Yolcu.Soyad ?? "");
                        command.Parameters.AddWithValue("@tc", Yolcu.TC ?? "");
                        command.Parameters.AddWithValue("@telefon", Yolcu.Telefon ?? "");

                        command.ExecuteNonQuery();
                    }
                }
                return RedirectToPage("Index");
            }
            catch
            {
                return Page();
            }
        }
    }
}

