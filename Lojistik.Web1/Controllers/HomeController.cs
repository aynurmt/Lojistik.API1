using Lojistik.Web1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;

namespace Lojistik.Web1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string apiBaseUrl = "http://localhost:5279/api/Ilan";

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 1. ÝLAN LÝSTELEME, ARAMA VE SOL MENÜ KATEGORÝ FÝLTRELEME
        public async Task<IActionResult> Index(string search, string kategori)
        {
            var client = _httpClientFactory.CreateClient();
            List<IlanViewModel> ilanlar = new();

            try
            {
                var response = await client.GetAsync($"{apiBaseUrl}/ilanliste");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    ilanlar = JsonSerializer.Deserialize<List<IlanViewModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    // A) Eðer üstteki arama kutusuna yazý yazýldýysa baþlýða göre süz
                    if (!string.IsNullOrEmpty(search))
                    {
                        ilanlar = ilanlar.Where(x => x.Baslik.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
                    }

                    // B) Eðer sol menüden bir kategoriye (Karayolu, Demiryolu vb.) týklandýysa süz
                    if (!string.IsNullOrEmpty(kategori))
                    {
                        ilanlar = ilanlar.Where(x => x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList();
                    }
                }
            }
            catch (Exception)
            {
                ViewBag.Hata = "API Servisine baðlanýlamadý. Portu kontrol et kanka!";
            }

            return View(ilanlar);
        }

        // 2. YENÝ ÝLAN EKLEME SAYFASI (GET)
        public IActionResult IlanEkle()
        {
            return View();
        }

        // 3. YENÝ ÝLAN EKLEME (POST)
        [HttpPost]
        public async Task<IActionResult> IlanEkle(IlanViewModel yeniIlan)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonIlan = JsonSerializer.Serialize(yeniIlan);
            var content = new StringContent(jsonIlan, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync($"{apiBaseUrl}/ilanekle", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var hataDetay = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"API Hatasý: {response.StatusCode} - {hataDetay}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"API Baðlantý Hatasý: {ex.Message}");
            }

            return View(yeniIlan);
        }

        // 4. ÝLAN SÝLME MECHANISM
        public async Task<IActionResult> IlanSil(int id)
        {
            var client = _httpClientFactory.CreateClient();
            try
            {
                await client.DeleteAsync($"{apiBaseUrl}/ilansil/{id}");
            }
            catch (Exception)
            {
                // Hata günlüðe kaydedilebilir
            }

            return RedirectToAction("Index");
        }
    }
}