using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Healthy.DTO.DTOs;

namespace Healthy.DAL.Abstract
{
   
        public interface IUyeRepository
        {
            List<Uye> GetAll();

            Uye Login(string email, string password);

            Uye Register(UyeDTO yeniUye);
        }
    
}
