using Microsoft.EntityFrameworkCore;
using Repositorio.Contrato;
using Repositorio.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositorio
{
    public class GenericRepository<Tmodelo> : IGenericRepository<Tmodelo> where Tmodelo : class
    {
        private readonly PruebaContext _context;

        public GenericRepository(PruebaContext _contexto)
        {
            _context = _contexto;
        }

        public async Task<Tmodelo> Obtener(Expression<Func<Tmodelo, bool>> Filtro)
        {
            try
            {
                Tmodelo modelo = await _context.Set<Tmodelo>().FirstOrDefaultAsync(Filtro);
                return modelo;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<Tmodelo> Crear(Tmodelo modelo)
        {
            try
            {
                _context.Set<Tmodelo>().AddAsync(modelo);
                await _context.SaveChangesAsync();
                return modelo;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> Editar(Tmodelo modelo)
        {
            try
            {
                _context.Set<Tmodelo>().Update(modelo);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(Tmodelo modelo)
        {
            try
            {
                _context.Set<Tmodelo>().Remove(modelo);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

      
    }
}
