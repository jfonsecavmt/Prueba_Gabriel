using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Modelos;
using Modelos.DTOS;
using Repositorio.Contrato;
using Servicios.Contarto;

namespace Servicios
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IGenericRepository<Pelicula> _pelicularepository;
        private readonly IMapper _mapper;
        public PeliculaService(IMapper mapper, IGenericRepository<Pelicula> pelicularepository)
        {
            this._mapper = mapper;
            this._pelicularepository = pelicularepository;
        }

        public async Task<PeliculaDTO> ObtenerPorID(int id)
        {

            try{
                var peliculaEncontrada = await _pelicularepository.Obtener(
                u => u.Id == id);

                if (peliculaEncontrada.Id == 0)
                {
                    throw new TaskCanceledException("No existe la pelicula en el registro");
                }

                return _mapper.Map<PeliculaDTO>(peliculaEncontrada);
            }
            catch
            {
                throw;
            }
        }

        public async Task<PeliculaDTO> Registrar(PeliculaDTO peliculaDTO)
        {
            try
            {
                var pelicula = await _pelicularepository.Crear(_mapper.Map<Pelicula>(peliculaDTO));
                if (pelicula.Id == 0)
                {
                    throw new TaskCanceledException("No se pudo registrar la pelicula");
                }
                return _mapper.Map<PeliculaDTO>(peliculaDTO);
            }
            catch
            {
                throw;
            }
        }

    

        public async Task<bool> Modificar( PeliculaDTO peliculaDTO)
        {
            try
            {
                var pelicula = _mapper.Map<Pelicula>(peliculaDTO);

                var peliculaEncontrada = await _pelicularepository.Obtener(
                    u => u.Id == pelicula.Id
                    );
                if(peliculaEncontrada == null)
                {
                    throw new TaskCanceledException("La pelicula no existe");
                }
                peliculaEncontrada.Nombre = pelicula.Nombre;

                bool respuesta = await _pelicularepository.Editar(peliculaEncontrada);

                if (!respuesta)
                {
                    throw new TaskCanceledException("No se pudo editar el registro");
                }
                return respuesta;
            }
            catch
            {
                throw;
            }

        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var pelicula = await _pelicularepository.Obtener(
                u => u.Id == id
                );

                if (pelicula == null)
                {
                    throw new TaskCanceledException("No se encontro la pelicula");
                }

                bool respuesta = await _pelicularepository.Eliminar(_mapper.Map<Pelicula>(pelicula));

                return respuesta;
            }
            catch
            {
                throw;
            }
             
        }


     

        async Task<IEnumerable<PeliculaDTO>> IPeliculaService.ObtenerPorFecha(string FechaPublicacion)
        {
            try
            {
                if (FechaPublicacion == null)
                {
                    throw new Exception("Fecha requerida");
                }
                var pelicula = await _pelicularepository.Obtener(
                    u => u.FechaPublicacion == FechaPublicacion
                    );
                if (pelicula.Id == 0)
                {
                    throw new Exception("La fecha es requerida.");
                }
                return _mapper.Map<IEnumerable<PeliculaDTO>>(pelicula);
            }catch
            {
                throw;
            }
        }
    }

}
