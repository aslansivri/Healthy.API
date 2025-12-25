using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;

namespace Healthy.DALL.Abstract
{
    public interface IKategoriRepository
    {
        List<Kategori> GetKategoriler();
    }
}
