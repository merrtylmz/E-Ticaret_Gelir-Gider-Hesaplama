// Models/Gelir.cs

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GelirTablosuProjesi.Models
{
    public class Gelir
    {
        [Key] // Bu alanın birincil anahtar (Primary Key) olduğunu belirtir.
        public int Id { get; set; }

        [Required] // Bu alanın doldurulmasının zorunlu olduğunu belirtir.
        public string Platform { get; set; } // "Hepsiburada" veya "Trendyol"

        [Display(Name = "Satış Tarihi")]
        public DateTime SatisTarihi { get; set; }

        [Display(Name = "Ürün Satış Fiyatı")]
        [Column(TypeName = "decimal(18, 2)")] // Veritabanında parasal değerler için uygun format
        public decimal UrunSatisFiyati { get; set; }

        [Display(Name = "Komisyon Oranı (%)")]
        public int KomisyonOrani { get; set; }

        [Display(Name = "Stopaj Oranı (%)")]
        public int StopajOrani { get; set; }

        [Display(Name = "Kargo Ücreti (TL)")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal KargoUcreti { get; set; }

        [Display(Name = "Paketleme Gideri (TL)")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal PaketlemeGideri { get; set; }

        // Bu alanlar veritabanına kaydedilecek ama formda gösterilmeyecek.
        // Hesaplamaları Controller içinde yapıp buraya atayacağız.
        [Display(Name = "Toplam Gider")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ToplamGider { get; set; }

        [Display(Name = "Net Kâr")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal NetKar { get; set; }
       
    }
}