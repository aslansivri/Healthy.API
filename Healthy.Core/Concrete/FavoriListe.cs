using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthy.Core.Concrete
{
    public class FavoriListe
    {
        public int FavoriListeId { get; set; }
        public int KullaniciId { get; set; } 
        public int UrunId { get; set; }

        public virtual Urun Urun { get; set; }
    }
}
