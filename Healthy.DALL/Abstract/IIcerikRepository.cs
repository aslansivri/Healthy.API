using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.DTO.DTOs;

namespace Healthy.DALL.Abstract
{
    public interface IIcerikRepository
    {
        Task<List<IcerikDTO1>> GetAllIceriklerAsync();
    }
}
