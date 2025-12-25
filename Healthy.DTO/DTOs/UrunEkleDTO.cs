using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.DTO.DTOs
{
    public class UrunEkleDTO
    {
        public string UrunAdi { get; set; }
        public int KategoriId { get; set; }
        public int UreticiId { get; set; }
        public int CreatedBy { get; set; } = 1; // Varsayılan olarak 1 atayabiliriz
        public List<int> IcerikIdler { get; set; } // Seçilen 10 içerik
    }
}
