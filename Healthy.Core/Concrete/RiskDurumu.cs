using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class RiskDurumu
    {
        public int RiskDurumuId { get; set; }

        public string RiskSeviyesi { get; set; }

        public virtual List<Icerik> Icerikler { get; set; }


    }
}
