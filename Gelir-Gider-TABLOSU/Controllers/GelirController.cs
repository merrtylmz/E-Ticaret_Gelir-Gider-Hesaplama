using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GelirTablosuProjesi.Data;
using GelirTablosuProjesi.Models;

namespace Gelir_Gider_TABLOSU.Controllers
{
    public class GelirController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GelirController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Gelir
        // GET: Gelir
        // Bu metot, veritabanındaki tüm gelir kayıtlarını çeker ve listeler.
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki tüm satışları en yeniden en eskiye doğru sıralayarak alıyoruz.
            var tumSatislar = await _context.Gelirler.OrderByDescending(g => g.SatisTarihi).ToListAsync();

            // BU AYIN TOPLAM KÂRINI HESAPLAMA
            var buAylikKar = tumSatislar
                .Where(g => g.SatisTarihi.Year == DateTime.Now.Year && g.SatisTarihi.Month == DateTime.Now.Month)
                .Sum(g => g.NetKar);

            // GRAFİK VERİLERİNİ HAZIRLAMA (Son 15 günün günlük kârları)
            var son15GunlukSatislar = tumSatislar
                .Where(g => g.SatisTarihi >= DateTime.Now.AddDays(-15))
                .GroupBy(g => g.SatisTarihi.Date) // Satışları güne göre grupla
                .Select(grup => new
                {
                    Tarih = grup.Key,
                    GunlukKar = grup.Sum(s => s.NetKar) // Her günün kârını topla
                })
                .OrderBy(x => x.Tarih) // Tarihe göre sırala
                .ToList();

            // ViewModel'ı oluşturup hesapladığımız verilerle dolduruyoruz.
            var viewModel = new GelirIndexViewModel
            {
                SonSatislar = tumSatislar,
                BuAylikKar = buAylikKar,
                GrafikTarihEtiketleri = son15GunlukSatislar.Select(g => g.Tarih.ToString("dd.MM")).ToList(),
                GrafikGunlukKarlar = son15GunlukSatislar.Select(g => g.GunlukKar).ToList()
            };

            // Hazırladığımız dolu modeli View'a gönderiyoruz.
            return View(viewModel);
        }

        // GET: Gelir/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gelir = await _context.Gelirler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gelir == null)
            {
                return NotFound();
            }

            return View(gelir);
        }

        // GET: Gelir/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gelir/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken] // Güvenlik için eklenir.
        public async Task<IActionResult> Create(Gelir gelir)
        {
            // ModelState.IsValid, formdan gelen verilerin modele uygun olup olmadığını kontrol eder.
            // Örneğin Required olarak işaretlediğimiz bir alan boşsa, IsValid false olur.
            if (ModelState.IsValid)
            {
                // --------- HESAPLAMA MANTIĞI BURADA BAŞLIYOR ---------

                // 1. Komisyon Tutarını Hesapla
                decimal komisyonTutari = gelir.UrunSatisFiyati * ((decimal)gelir.KomisyonOrani / 100);

                // 2. Stopaj Tutarını Hesapla
                decimal stopajTutari = gelir.UrunSatisFiyati * ((decimal)gelir.StopajOrani / 100);

                // 3. Toplam Gideri Hesapla
                decimal toplamGider = komisyonTutari + stopajTutari + gelir.KargoUcreti + gelir.PaketlemeGideri;

                // 4. Net Kârı Hesapla
                decimal netKar = gelir.UrunSatisFiyati - toplamGider;

                // --------- HESAPLAMA MANTIĞI BİTTİ ---------


                // Hesaplanan değerleri ve o anki tarihi modelimize atıyoruz.
                gelir.ToplamGider = toplamGider;
                gelir.NetKar = netKar;
                gelir.SatisTarihi = DateTime.Now; // Kaydın oluşturulduğu anki tarih ve saat

                // Hazırladığımız 'gelir' nesnesini veritabanına eklenmek üzere işaretliyoruz.
                _context.Add(gelir);

                // İşaretlenen tüm değişiklikleri veritabanına kaydediyoruz.
                await _context.SaveChangesAsync();

                // İşlem başarılı olduktan sonra kullanıcıyı liste sayfasına (Index) yönlendiriyoruz.
                return RedirectToAction("Index");
            }

            // Eğer ModelState.IsValid false ise, bir hata var demektir.
            // Kullanıcının girdiği verilerle birlikte formu tekrar gösteriyoruz ki hatalarını düzeltebilsin.
            return View(gelir);
        }

        // GET: Gelir/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gelir = await _context.Gelirler.FindAsync(id);
            if (gelir == null)
            {
                return NotFound();
            }
            return View(gelir);
        }

        // POST: Gelir/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Tarih,Aciklama,Tutar")] Gelir gelir)
        {
            if (id != gelir.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gelir);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GelirExists(gelir.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gelir);
        }

        // GET: Gelir/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gelir = await _context.Gelirler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gelir == null)
            {
                return NotFound();
            }

            return View(gelir);
        }

        // POST: Gelir/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gelir = await _context.Gelirler.FindAsync(id);
            if (gelir != null)
            {
                _context.Gelirler.Remove(gelir);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GelirExists(int id)
        {
            return _context.Gelirler.Any(e => e.Id == id);
        }
        public IActionResult AylikKazanc()
        {
            // Şimdilik boş, sonra veri ekleyeceğiz
            return View();
        }

        public IActionResult ToplamKazanc()
        {
            // Şimdilik boş, sonra veri ekleyeceğiz
            return View();
        }

        public IActionResult Kariniz()
        {
            // Şimdilik boş, sonra veri ekleyeceğiz
            return View();
        }

       
 
    }
}
