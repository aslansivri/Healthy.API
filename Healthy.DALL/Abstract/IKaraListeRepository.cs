using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.DTO.DTOs;

namespace Healthy.DALL.Abstract
{
    public interface IKaraListeRepository
    {
        Task<List<UrunDTO>> GetKaraListeAsync(int kullaniciId);
        Task<bool> EkleKaraListeAsync(int kullaniciId, int urunId);
        Task<bool> SilKaraListeAsync(int kullaniciId, int urunId);
    }
}
