using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.DTO.DTOs
{
    public class IcerikDTO
    {
        public int IcerikId { get; set; }
        public string IcerikAdi { get; set; }
        public string IcerikBilgi { get; set; }
        public int RiskDurumuId { get; set; }
        public string RiskSeviyesi { get; set; }
    }
}
