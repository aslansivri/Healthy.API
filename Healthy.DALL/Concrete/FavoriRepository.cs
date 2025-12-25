using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Healthy.DALL.Concrete
{
    public class FavoriRepository : IFavoriRepository
    {
        private readonly HealthyContext _context;

        public FavoriRepository(HealthyContext context)
        {
            _context = context;
        }
        public async Task<bool> EkleFavoriAsync(int kullaniciId, int urunId)
        {
            var favori = new FavoriListe
            {
                KullaniciId = kullaniciId,
                UrunId = urunId
            };

            _context.FavoriListe.Add(favori);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<UrunDTO>> GetFavoriUrunlerAsync(int kullaniciId)
        {
            var favoriUrunler = await _context.FavoriListe
           .Where(f => f.KullaniciId == kullaniciId)
           .Include(f => f.Urun)
           .ThenInclude(u => u.Kategori)
           .Include(f => f.Urun)
           .ThenInclude(u => u.Uretici)
           .Select(f => new UrunDTO
        {
            Id = f.Urun.UrunId,
            Ad = f.Urun.UrunAdi,
            KategoriId = f.Urun.KategoriId,
            KategoriAdi = f.Urun.Kategori.KategoriAdi,
            UreticiId = f.Urun.UreticiId,
            UreticiAdi = f.Urun.Uretici.UreticiAdi
        })
        .ToListAsync();

            return favoriUrunler;
        }

        public async Task<bool> SilFavoriAsync(int kullaniciId, int urunId)
        {
            var favori = await _context.FavoriListe.FirstOrDefaultAsync(f => f.KullaniciId == kullaniciId && f.UrunId == urunId);
            if (favori == null) return false;

            _context.FavoriListe.Remove(favori);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
