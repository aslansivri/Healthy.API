using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Healthy.DALL.Concrete
{
    public class KaraListeRepository : IKaraListeRepository
    {
        private readonly HealthyContext _context;

        public KaraListeRepository(HealthyContext context)
        {
            _context = context;
        }

       
        public async Task<List<UrunDTO>> GetKaraListeAsync(int kullaniciId)
        {
            return await _context.KaraListe
                .Where(k => k.KullaniciId == kullaniciId)
                .Include(k => k.Urun)
                .Select(k => new UrunDTO
                {
                    Id = k.Urun.UrunId,
                    Ad = k.Urun.UrunAdi,
                    KategoriId = k.Urun.KategoriId,
                    KategoriAdi = k.Urun.Kategori.KategoriAdi,
                    UreticiId = k.Urun.UreticiId,
                    UreticiAdi = k.Urun.Uretici.UreticiAdi
                })
                .ToListAsync();
        }

        
        public async Task<bool> EkleKaraListeAsync(int kullaniciId, int urunId)
        {
            if (!_context.KaraListe.Any(k => k.KullaniciId == kullaniciId && k.UrunId == urunId))
            {
                _context.KaraListe.Add(new Core.Concrete.KaraListe
                {
                    KullaniciId = kullaniciId,
                    UrunId = urunId
                });
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        
        public async Task<bool> SilKaraListeAsync(int kullaniciId, int urunId)
        {
            var karaListe = await _context.KaraListe
                .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.UrunId == urunId);

            if (karaListe != null)
            {
                _context.KaraListe.Remove(karaListe);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}

