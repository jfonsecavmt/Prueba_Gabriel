using Modelos;
using Modelos.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Contarto
{
    public interface IPeliculaService
    {
        Task<PeliculaDTO> ObtenerPorID(int id);
        Task<PeliculaDTO> Registrar(PeliculaDTO peliculaDTO);
        Task<bool> Modificar( PeliculaDTO peliculaDTO);
        Task<bool> Eliminar(int id);
        Task<IEnumerable<PeliculaDTO>> ObtenerPorFecha(string FechaPublicacion);


    }
}
