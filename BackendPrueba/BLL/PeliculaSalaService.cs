using AutoMapper;
using Modelos;
using Modelos.DTOS;
using Repositorio.Contrato;
using Servicios.Contarto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios
{
    public class PeliculaSalaService : IPeliculaSalaService
    {
        private readonly IGenericRepository<PeliculaSala> _repository;
        private readonly IMapper _mapper;
        public PeliculaSalaService(IGenericRepository<PeliculaSala> _repository, IMapper mapper)
        {
            this._repository = _repository;
            this._mapper = mapper;
        }

        public async Task<PeliculaSalaDTO> ObtenerPorID(int idPelicula, int idSala)
        {
            try
            {
                var pelicula = await _repository.Obtener(
                    u => u.IdPelicula == idPelicula &&
                    u.IdSala == idSala
                );
                var peliculaSala = _mapper.Map<PeliculaSalaDTO>(pelicula);
                return peliculaSala;
            }
            catch
            {
                throw;
            }

        }

        public async Task<PeliculaSalaDTO> RegistrarPeliculaSala(PeliculaSalaDTO peliculaSalaDTO)
        {

            try
            {
                var pelicula = await _repository.Crear(_mapper.Map<PeliculaSala>(peliculaSalaDTO));
                if (pelicula == null)
                {
                    throw new Exception("No se pudo registrar la pelicula en la sala");
                }
                return _mapper.Map<PeliculaSalaDTO>(pelicula);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> EliminarPeliculaSala(int id)
        {
            try
            {
                var pelicula = await _repository.Obtener(
                    u => u.Id == id
                );

                var peliculaEncontrada = _mapper.Map<PeliculaSalaDTO>(pelicula);

                if (peliculaEncontrada == null)
                {
                    throw new Exception("No se pudo encontrar la pelicula");
                }

                bool respuesta = await _repository.Eliminar(_mapper.Map<PeliculaSala>(pelicula));

                return respuesta;
            }
            catch
            {
                throw;
            }
        }
    }
}
