using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api")]
    public class HomeController : Controller
    {
        public string Index()
        {
            return "Hello, welocme to my API!";
        }

        [HttpGet("hai")]

        public string Hai([FromQuery] string nama)

        {
            return "Hello, " + nama + "!";
        }

        [HttpGet("jsontest/produk-summary")]

        public object ProductSummary()
        {
            return new
            {
                jumlahProduk = 25,
                rataRataHarga = 15400,
                produkTertinggi = new { id = 8, nama = "Kabel HDMI", harga = 75000 },
                produkTerendah = new { id = 1, nama = "Penghapus", harga = 1500 }

            };

        }

        [HttpGet("jsontest/produk-grouped")]

        public object ProductGrouped()
        {
            return new
            {
                Elektronik = new object[]
            {
                 new { id = 1, nama = "Keyboard" },
                 new { id = 2, nama = "mouse"}
            },


                ATK = new object[]
            {
                 new { id = 3, nama = "buku" },
                 new { id = 4, nama = "pulpen"}
            }
            };
        }

        [HttpGet("jsontest/summary")]
        public object Summary()
        {
            return new
            {
                totalProduk = 12,
                produkTermahal = new { id = 4, nama = "Laptop", harga = 8000000 },
                produkTermurah = new { id = 1, nama = "Pensil", harga = 2000 },

                daftarProduk = new object[]
                {
                     new { id = 1, nama = "pensil" },
                     new { id = 2, nama = "Buku"}
                }

            };
        }

    }
}