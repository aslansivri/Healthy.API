using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class Kategori
    {
        public int KategoriId { get; set; }

        public string KategoriAdi { get; set; }

        public virtual List<Urun> Urunler { get; set; }


    }
}
