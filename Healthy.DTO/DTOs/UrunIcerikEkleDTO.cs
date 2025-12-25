using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.DTO.DTOs
{
    public class UrunIcerikEkleDTO
    {
        public int UrunId { get; set; }
        public List<int> IcerikIdler { get; set; }
    }
}
