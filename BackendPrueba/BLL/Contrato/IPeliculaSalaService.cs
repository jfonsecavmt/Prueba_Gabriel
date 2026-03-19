using Modelos.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Contarto
{
    public interface IPeliculaSalaService
    {
        Task<PeliculaSalaDTO> ObtenerPorID(int idPelicula, int idSala);
        Task<PeliculaSalaDTO> RegistrarPeliculaSala(PeliculaSalaDTO peliculaSalaDTO);
        Task<bool> EliminarPeliculaSala(int id);
    }
}
