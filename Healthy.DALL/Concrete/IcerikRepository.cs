using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Healthy.DALL.Concrete
{
    public class IcerikRepository:IIcerikRepository
    {
        private readonly HealthyContext _context;

        public IcerikRepository(HealthyContext context)
        {
            _context = context;
        }

        public async Task<List<IcerikDTO1>> GetAllIceriklerAsync()
        {
            return _context.Icerik
        .OrderBy(i => i.IcerikAdi) // **İçerik adlarına göre sıralayalım (opsiyonel)**
        .Select(i => new IcerikDTO1
        {
            IcerikId = i.IcerikId,
            IcerikAdi = i.IcerikAdi
        }).ToList();
        }
    }
}
