using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.DTO.DTOs;

namespace Healthy.DALL.Abstract
{
    public interface IUrunRepository
    {
        List<UrunDTO> GetUrunler();

        Task<UrunDTO> GetUrunDetayAsync(int id);

        Task<int> EkleUrunAsync(UrunEkleDTO urunDto);

        Task<bool> EkleUrunIcerikAsync(int urunId, List<int> icerikIdler);

        Task<bool> EkleTekIcerikAsync(int urunId, int icerikId);

        Task<bool> EkleUrunVeIcerikAsync(UrunEkleDTO urunDto);
    }
}
