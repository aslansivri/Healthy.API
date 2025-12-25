using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Healthy.Core.Contexts;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;

namespace Healthy.DALL.Concrete
{
    public class UyeRepository : IUyeRepository
    {
        private HealthyContext _context;

        public UyeRepository(HealthyContext context)
        {
            _context = context;
        }
        public List<Uye> GetAll()
        {
            return _context.Uye.ToList();
        }

        public Uye Login(string email, string password)
        {
            return _context.Uye.FirstOrDefault(u => u.MailAdresi == email && u.UyeSifre == password);
        }

        public Uye Register(UyeDTO yeniUyeDTO)
        {
            var yeniUye = new Uye
            {
                UyeAdi = yeniUyeDTO.UyeAdi,
                UyeSoyadi = yeniUyeDTO.UyeSoyadi,
                MailAdresi = yeniUyeDTO.MailAdresi,
                UyeSifre = yeniUyeDTO.UyeSifre
            };

            _context.Uye.Add(yeniUye);
            _context.SaveChanges();
            return yeniUye;
        }
    }
}
