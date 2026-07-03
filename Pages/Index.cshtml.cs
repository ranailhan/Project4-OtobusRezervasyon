using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace OtobusRezervasyon.Pages
{
    public class IndexModel : PageModel
    {
        public int SoforSayisi { get; set; }
        public int OtobusSayisi { get; set; }
        public int YolcuSayisi { get; set; }

        public void OnGet()
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Þoför sayýsý
                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Soforler", connection))
                    {
                        SoforSayisi = (int)command.ExecuteScalar();
                    }

                    // Otobüs sayýsý
                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Otobusler", connection))
                    {
                        OtobusSayisi = (int)command.ExecuteScalar();
                    }

                    // Yolcu sayýsý
                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Yolcular", connection))
                    {
                        YolcuSayisi = (int)command.ExecuteScalar();
                    }
                }
            }
            catch { }
        }
    }
}
