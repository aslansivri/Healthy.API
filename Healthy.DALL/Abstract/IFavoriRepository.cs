using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.DTO.DTOs;

namespace Healthy.DALL.Abstract
{
    public interface IFavoriRepository
    {
        Task<bool> EkleFavoriAsync(int kullaniciId, int urunId);

        Task<List<UrunDTO>> GetFavoriUrunlerAsync(int kullaniciId);

        Task<bool> SilFavoriAsync(int kullaniciId, int urunId);
    }
}
