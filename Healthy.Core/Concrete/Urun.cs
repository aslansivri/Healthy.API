using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class Urun
    {
        public int UrunId { get; set; }

        public string UrunAdi { get; set; }

        public int CreatedBy { get; set; } = 1;

        public DateTime CreatedDate { get; set; } = DateTime.Now;


        public int KategoriId { get; set; }

        public virtual Kategori Kategori { get; set; }

        public int UreticiId { get; set; }

        public virtual Uretici Uretici { get; set; }

        public virtual List<UrunIcerik> UrunIcerik { get; set; }




    }
}
