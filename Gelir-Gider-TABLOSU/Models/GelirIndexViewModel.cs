// Models/GelirIndexViewModel.cs
namespace GelirTablosuProjesi.Models
{
    public class GelirIndexViewModel
    {
        // Tabloda göstereceğimiz son satışların listesi
        public List<Gelir> SonSatislar { get; set; }

        // Kartta göstereceğimiz bu ayki toplam kâr
        public decimal BuAylikKar { get; set; }

        // Grafik için tarih etiketleri (Örn: "10.08", "11.08")
        public List<string> GrafikTarihEtiketleri { get; set; }

        // Grafikteki her bir tarihe karşılık gelen toplam kâr miktarları
        public List<decimal> GrafikGunlukKarlar { get; set; }
    }
}