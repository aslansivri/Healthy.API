using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Healthy.DALL.Concrete
{
    public class UrunRepository : IUrunRepository
    {
        private readonly HealthyContext _context;

        public UrunRepository(HealthyContext context)
        {
            _context = context;
        }

        public async Task<bool> EkleTekIcerikAsync(int urunId, int icerikId)
        {
            // **Önce ürünün var olup olmadığını kontrol et**
            var urun = await _context.Urun.FindAsync(urunId);
            if (urun == null)
            {
                throw new Exception("Belirtilen ürün bulunamadı.");
            }

            // **Şu ana kadar eklenmiş içerik sayısını kontrol et**
            int mevcutIcerikSayisi = await _context.UrunIcerik.CountAsync(ui => ui.UrunId == urunId);

            if (mevcutIcerikSayisi >= 10)
            {
                throw new Exception("Bu ürüne en fazla 10 içerik eklenebilir.");
            }

            // **Aynı içerik zaten eklenmiş mi? Kontrol edelim**
            var mevcutKayit = await _context.UrunIcerik
                .FirstOrDefaultAsync(ui => ui.UrunId == urunId && ui.IcerikId == icerikId);

            if (mevcutKayit != null)
            {
                throw new Exception("Bu içerik zaten eklenmiş.");
            }

            // **Yeni içerik ekleyelim**
            var urunIcerik = new UrunIcerik
            {
                UrunId = urunId,
                IcerikId = icerikId
            };

            _context.UrunIcerik.Add(urunIcerik);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> EkleUrunAsync(UrunEkleDTO urunDto)
        {
            // Yeni ürünü oluşturuyoruz
            var urun = new Urun
            {
                UrunAdi = urunDto.UrunAdi,
                KategoriId = urunDto.KategoriId,
                UreticiId = urunDto.UreticiId,
                CreatedBy = urunDto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            // **Önce ürünü veritabanına kaydediyoruz**
            _context.Urun.Add(urun);
            await _context.SaveChangesAsync(); // **Burada ürüne ID atanıyor!**

            return urun.UrunId; // **Eklenen ürünün ID’sini döndürüyoruz**
        }

        //public Task<bool> EkleUrunIcerikAsync(int urunId, List<int> icerikIdler)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<bool> EkleUrunIcerikAsync(int urunId, List<int> icerikIdler)
        {
            if (icerikIdler == null || icerikIdler.Count != 10)
            {
                throw new Exception("Ürün tam olarak 10 içerik içermelidir.");
            }

            // **Ürünün var olup olmadığını kontrol et**
            var urun = await _context.Urun.FindAsync(urunId);
            if (urun == null)
            {
                throw new Exception("Belirtilen ürün bulunamadı.");
            }

            // **Önce mevcut içerikleri temizleyelim (Eğer güncelleniyorsa)**
            var mevcutIcerikler = _context.UrunIcerik.Where(ui => ui.UrunId == urunId);
            _context.UrunIcerik.RemoveRange(mevcutIcerikler);
            await _context.SaveChangesAsync(); // **Mevcut kayıtları sildik!**

            // **Şimdi 10 içerik için UrunIcerik tablosuna ekleme yapıyoruz**
            foreach (var icerikId in icerikIdler)
            {
                var urunIcerik = new UrunIcerik
                {
                    UrunId = urunId,
                    IcerikId = icerikId
                };
                _context.UrunIcerik.Add(urunIcerik);
            }

            // **Yeni içerikleri ekliyoruz**
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EkleUrunVeIcerikAsync(UrunEkleDTO urunDto)
        {
            if (urunDto.IcerikIdler == null || urunDto.IcerikIdler.Count != 10)
            {
                throw new Exception("Ürün tam olarak 10 içerik içermelidir.");
            }

            // **Yeni ürünü oluştur**
            var urun = new Urun
            {
                UrunAdi = urunDto.UrunAdi,
                KategoriId = urunDto.KategoriId,
                UreticiId = urunDto.UreticiId,
                CreatedBy = urunDto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            // **Önce ürünü kaydet**
            _context.Urun.Add(urun);
            await _context.SaveChangesAsync(); // **Burada ürüne ID atanıyor!**

            // **Şimdi UrunIcerik tablosuna 10 içerik için giriş yapıyoruz**
            foreach (var icerikId in urunDto.IcerikIdler)
            {
                var urunIcerik = new UrunIcerik
                {
                    UrunId = urun.UrunId, // Yeni eklenen ürünün ID’si
                    IcerikId = icerikId
                };
                _context.UrunIcerik.Add(urunIcerik);
            }

            // **UrunIcerik kayıtlarını kaydet**
            await _context.SaveChangesAsync();

            return true;
        }

        //public async Task<bool> EkleUrunAsync(UrunEkleDTO urunDto)
        //{
        //    if (urunDto.IcerikIdler == null || urunDto.IcerikIdler.Count != 10)
        //    {
        //        throw new Exception("Ürün tam olarak 10 içerik içermelidir.");
        //    }

        //    // Yeni ürünü oluşturuyoruz
        //    var urun = new Urun
        //    {
        //        UrunAdi = urunDto.UrunAdi,
        //        KategoriId = urunDto.KategoriId,
        //        UreticiId = urunDto.UreticiId,
        //        CreatedBy = urunDto.CreatedBy,
        //        CreatedDate = DateTime.Now
        //    };

        //    // **Önce ürünü veritabanına kaydediyoruz**
        //    _context.Urun.Add(urun);
        //    await _context.SaveChangesAsync(); // **Burada ürüne ID atanıyor!**

        //    // **Şimdi 10 içerik için UrunIcerik tablosuna giriş yapıyoruz**
        //    foreach (var icerikId in urunDto.IcerikIdler)
        //    {
        //        var urunIcerik = new UrunIcerik
        //        {
        //            UrunId = urun.UrunId, // **Yeni eklenen ürünün ID'si**
        //            IcerikId = icerikId
        //        };
        //        _context.UrunIcerik.Add(urunIcerik);
        //    }

        //    // **UrunIcerik kayıtlarını kaydediyoruz**
        //    await _context.SaveChangesAsync();

        //    return true;
        //}

        public async Task<UrunDTO> GetUrunDetayAsync(int id)
        {
            var urun = await _context.Urun
        .Include(u => u.Kategori)
        .Include(u => u.Uretici)
        .Include(u => u.UrunIcerik)
            .ThenInclude(ui => ui.Icerik)
                .ThenInclude(i => i.RiskDurumu)
        .Where(u => u.UrunId == id)
        .Select(u => new UrunDTO
        {
            Id = u.UrunId,
            Ad = u.UrunAdi,
            CreatedBy = u.CreatedBy,
            KategoriId = u.KategoriId,
            KategoriAdi = u.Kategori.KategoriAdi,
            UreticiId = u.UreticiId,
            UreticiAdi = u.Uretici.UreticiAdi,
            Icerikler = u.UrunIcerik.Select(ui => new IcerikDTO
            {
                IcerikId = ui.Icerik.IcerikId,
                IcerikAdi = ui.Icerik.IcerikAdi,
                IcerikBilgi = ui.Icerik.IcerikBilgi,
                RiskDurumuId = ui.Icerik.RiskDurumuId,
                RiskSeviyesi = ui.Icerik.RiskDurumu.RiskSeviyesi
            }).ToList()
        })
        .FirstOrDefaultAsync();

            return urun;
        }

        public List<UrunDTO> GetUrunler()
        {
            return _context.Urun
            .Include(u => u.Kategori)
            .Include(u => u.Uretici)
            .Select(u => new UrunDTO
            {
                Id = u.UrunId,
                Ad = u.UrunAdi,
                KategoriId = u.KategoriId,
                KategoriAdi = u.Kategori.KategoriAdi,
                UreticiId = u.UreticiId,
                UreticiAdi = u.Uretici.UreticiAdi,
                CreatedBy = u.CreatedBy
                
            })
            .ToList();
        }
    }
}
