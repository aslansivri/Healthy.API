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
    public class UreticiRepository:IUreticiRepository
    {
        private readonly HealthyContext _context;

        public UreticiRepository(HealthyContext context)
        {
            _context = context;
        }

        public List<Uretici> GetUreticiler()
        {
            return _context.Uretici.ToList();
        }
    }
}
