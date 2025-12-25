using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class Uretici
    {
        public int UreticiId { get; set; }

        public string UreticiAdi { get; set; }
        
        public virtual List<Urun> Urunler { get; set; }


    }
}
