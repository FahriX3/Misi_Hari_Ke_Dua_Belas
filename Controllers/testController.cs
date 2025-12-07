using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplicationTest.Helpers;

namespace WebApplicationTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class testController : ControllerBase
    {
        private readonly Koneksi _koneksi;

        public testController(Koneksi koneksi)
        {
            _koneksi = koneksi;
        }

        [HttpGet("produk-satu")]
        public IActionResult GetSatuProduk()
        {
            using var conn = _koneksi.GetConnection();
            conn.Open();
            string query = "SELECT TOP 1 id, NamaProduk, Harga FROM Produk";

            using (SqlCommand command = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var hasil = new
                        {
                            id = reader["id"],
                            nama = reader["NamaProduk"], 
                            harga = reader["Harga"]
                        };

                        return Ok(hasil);
                    }
                }
            }
            return NotFound("Data produk kosong.");
        }

        [HttpGet("produk-semua")]
        public IActionResult GetAllProduk()
        {
            using var conn = _koneksi.GetConnection();
            conn.Open();
            string query = "SELECT id, NamaProduk, Harga FROM Produk";

            using (SqlCommand command = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    var list = new List<object>();

                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = reader["id"],
                            nama = reader["NamaProduk"], 
                            harga = reader["Harga"]
                        });
                    }

                    return Ok(list);
                }
            }
        }

    }
}
