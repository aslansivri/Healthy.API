using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class Icerik
    {
        public int IcerikId { get; set; }

        public string IcerikAdi { get; set; }

        public int RiskDurumuId { get; set; }

        public string IcerikBilgi { get; set; }


        public virtual RiskDurumu RiskDurumu { get; set; }

        public virtual List<UrunIcerik> UrunIcerikler { get; set; }


    }
}
