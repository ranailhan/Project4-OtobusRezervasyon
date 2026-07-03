using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Yolcular
{
    public class DeleteModel : PageModel
    {
            public Yolcu yolcuBilgi = new Yolcu();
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
                        string sql = "select * from Yolcular where ID=@ID";
                        using (SqlCommand command = new SqlCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@ID", ID);
                            SqlDataReader reader = command.ExecuteReader();
                            if (reader.Read())
                            {
                                yolcuBilgi.ID = reader.GetInt32(0);
                                yolcuBilgi.Ad = reader.GetString(1);
                                yolcuBilgi.Soyad = reader.GetString(2);
                                yolcuBilgi.TC = reader.GetString(3);
                                yolcuBilgi.Telefon = reader.GetString(4);
                            }
                        }
                    }
                }
                catch { }
            }

            public void OnPost()
            {
                yolcuBilgi.ID = int.Parse(Request.Form["ID"]);

                try
                {
                    string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string sql = "delete from Yolcular where ID=@ID";
                        using (SqlCommand command = new SqlCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@ID", yolcuBilgi.ID);
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return;
                }

                successMessage = "Kayýt silindi";
                Response.Redirect("/Yolcular/Index");
            }
        }
    
}
