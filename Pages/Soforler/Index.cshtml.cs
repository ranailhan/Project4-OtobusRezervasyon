using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Soforler
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public List<Sofor> Soforler { get; set; } = new List<Sofor>();

        public string AraAlani { get; set; }
        public string AraMetni { get; set; }

        public void OnGet(string araAlani = "Ad", string araMetni = "")
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";

            AraAlani = araAlani;
            AraMetni = araMetni;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Soforler";

                    if (!string.IsNullOrEmpty(araMetni))
                    {
                        if (araAlani == "Ad")
                            sql += " WHERE Ad LIKE @ara";
                        else if (araAlani == "Soyad")
                            sql += " WHERE Soyad LIKE @ara";
                        else if (araAlani == "Email")
                            sql += " WHERE Email LIKE @ara";
                    }

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrEmpty(araMetni))
                            command.Parameters.AddWithValue("@ara", "%" + araMetni + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Sofor sofor = new Sofor()
                                {
                                    ID = reader.GetInt32(0),
                                    Ad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    Soyad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    Telefon = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                                Soforler.Add(sofor);
                            }
                        }
                    }
                }
            }
            catch { }
        }
    }
}
