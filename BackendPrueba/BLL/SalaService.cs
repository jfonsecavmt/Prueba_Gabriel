using Modelos;
using Modelos.DTOS;
using Repositorio.Contrato;
using Servicios.Contarto;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios
{
    public class SalaService: ISalaService
    {
        private readonly IGenericRepository<SalaCine> _repository;
        private readonly IMapper _mapper;

        public SalaService(IGenericRepository<SalaCine> repository, IMapper mapper)
        {
            this._repository = repository;
            this._mapper = mapper;
        }

        public async Task<SalaCineDTO> ObtenerPorID(int id)
        {
            try
            {
                var sala = await _repository.Obtener(
                u => u.Id == id
                );
                if (sala == null)
                {
                    throw new Exception("No se encontro la sala");
                }
                var salaEncontrada = _mapper.Map<SalaCineDTO>(sala);

                return salaEncontrada;
            }
            catch
            {
                throw;
            }
        }

        public async Task<SalaCineDTO> RegistrarSala(SalaCineDTO salaDTO)
        {
            try
            {
                var sala = await _repository.Crear(_mapper.Map<SalaCine>(salaDTO));
                return _mapper.Map<SalaCineDTO>(sala);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> ModificarSala(SalaCineDTO salaDTO)
        {

            try
            {
                var sala = _mapper.Map<SalaCine>(salaDTO);
                var salaEncontrada = await _repository.Obtener(
                u => u.Id == salaDTO.IdSala
                );

                if (salaEncontrada == null)
                {
                    throw new TaskCanceledException("No se encontro el registro");
                }

                salaEncontrada.Nombre = sala.Nombre;

                bool respuesta = await _repository.Editar(sala);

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

        public async Task<bool> EliminarSala(int id)
        {
            try
            {
                var sala = await _repository.Obtener(
               u => u.Id == id
               );

                var salaEncontrada = _mapper.Map<SalaCineDTO>(sala);

                if (salaEncontrada == null)
                {
                    throw new TaskCanceledException("No se encontro el registro");
                }

                bool respuesta = await _repository.Eliminar(_mapper.Map<SalaCine>(salaEncontrada));

                if (!respuesta)
                {
                    throw new TaskCanceledException("No se pudo eliminar el registro");
                }

                return respuesta;
            }catch
            {
                throw;
            }
            



        }

        

        
    }
}
