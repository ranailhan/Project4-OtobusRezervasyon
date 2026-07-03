using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Soforler
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Sofor Sofor { get; set; } = new Sofor();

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
                    string sql = "INSERT INTO Soforler (Ad, Soyad, Telefon, Email) VALUES (@ad, @soyad, @telefon, @email)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ad", Sofor.Ad ?? "");
                        command.Parameters.AddWithValue("@soyad", Sofor.Soyad ?? "");
                        command.Parameters.AddWithValue("@telefon", Sofor.Telefon ?? "");
                        command.Parameters.AddWithValue("@email", Sofor.Email ?? "");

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
