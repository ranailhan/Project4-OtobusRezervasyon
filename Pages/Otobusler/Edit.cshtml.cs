using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Otobusler
{
    public class EditModel : PageModel
    {
        public Otobus otubusBilgi = new Otobus();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            string ID = Request.Query["ID"];
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "select * from Otobusler where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            otubusBilgi.ID = reader.GetInt32(0);
                            otubusBilgi.Plaka = reader.GetString(1);
                            otubusBilgi.Kapasite = reader.GetInt32(2);
                            otubusBilgi.Model = reader.GetString(3);
                        }
                    }
                }
            }
            catch { }
        }

        public void OnPost()
        {
            otubusBilgi.ID = int.Parse(Request.Form["ID"]);
            otubusBilgi.Plaka = Request.Form["Plaka"];
            otubusBilgi.Kapasite = int.Parse(Request.Form["Kapasite"]);
            otubusBilgi.Model = Request.Form["Model"];

            if (otubusBilgi.Plaka.Length == 0 || otubusBilgi.Kapasite == 0 ||
                otubusBilgi.Model.Length == 0)
            {
                errorMessage = "Tüm alanlar zorunludur";
                return;
            }

            try
            {
                string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "update Otobusler set Plaka=@Plaka, Kapasite=@Kapasite, Model=@Model where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Plaka", otubusBilgi.Plaka);
                        command.Parameters.AddWithValue("@Kapasite", otubusBilgi.Kapasite);
                        command.Parameters.AddWithValue("@Model", otubusBilgi.Model);
                        command.Parameters.AddWithValue("@ID", otubusBilgi.ID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Kayýt baþarýlý";
            Response.Redirect("/Otobusler/Index");
        }
    }
}

