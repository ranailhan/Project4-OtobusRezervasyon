using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Otobusler
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Otobus Otobus { get; set; } = new Otobus();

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
                    string sql = "INSERT INTO Otobusler (Plaka, Kapasite, Model) VALUES (@plaka, @kapasite, @model)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@plaka", Otobus.Plaka ?? "");
                        command.Parameters.AddWithValue("@kapasite", Otobus.Kapasite);
                        command.Parameters.AddWithValue("@model", Otobus.Model ?? "");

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
