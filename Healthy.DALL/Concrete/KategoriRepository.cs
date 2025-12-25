using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;

namespace Healthy.DALL.Concrete
{
    public class KategoriRepository:IKategoriRepository
    {
        private readonly HealthyContext _context;

        public KategoriRepository(HealthyContext context)
        {
            _context = context;
        }

        public List<Kategori> GetKategoriler()
        {
            return _context.Kategori.ToList();
        }

    }
}
