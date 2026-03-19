using Modelos.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Contarto
{
    public interface ISalaService
    {
        Task<SalaCineDTO> ObtenerPorID(int id);
        Task<SalaCineDTO> RegistrarSala(SalaCineDTO salaDTO);
        Task<bool> ModificarSala( SalaCineDTO salaDTO);
        Task<bool> EliminarSala(int id);
    }
}
