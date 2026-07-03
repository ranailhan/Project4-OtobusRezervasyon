using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Soforler
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public Sofor Sofor { get; set; } = new Sofor();

        public void OnGet(int id)
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Soforler WHERE ID = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Sofor = new Sofor()
                                {
                                    ID = reader.GetInt32(0),
                                    Ad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    Soyad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    Telefon = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                            }
                        }
                    }
                }
            }
            catch { }
        }

        public IActionResult OnPost(int id)
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Soforler WHERE ID = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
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
