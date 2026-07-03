using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Otobusler
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public List<Otobus> Otobusler { get; set; } = new List<Otobus>();

        public string AraAlani { get; set; }
        public string AraMetni { get; set; }

        public void OnGet(string araAlani = "Plaka", string araMetni = "")
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";

            AraAlani = araAlani;
            AraMetni = araMetni;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Otobusler";

                    if (!string.IsNullOrEmpty(araMetni))
                    {
                        if (araAlani == "Plaka")
                            sql += " WHERE Plaka LIKE @ara";
                        else if (araAlani == "Model")
                            sql += " WHERE Model LIKE @ara";
                    }

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrEmpty(araMetni))
                            command.Parameters.AddWithValue("@ara", "%" + araMetni + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Otobus otobus = new Otobus()
                                {
                                    ID = reader.GetInt32(0),
                                    Plaka = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    Kapasite = reader.GetInt32(2),
                                    Model = reader.IsDBNull(3) ? "" : reader.GetString(3)
                                };
                                Otobusler.Add(otobus);
                            }
                        }
                    }
                }
            }
            catch { }
        }

    }
}
