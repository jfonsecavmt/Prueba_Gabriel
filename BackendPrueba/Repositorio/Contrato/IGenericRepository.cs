using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositorio.Contrato
{
    public interface IGenericRepository<Tmodel> where Tmodel : class
    {
        Task<Tmodel> Obtener(Expression<Func<Tmodel, bool>> Filtro);

        Task<Tmodel> Crear(Tmodel modelo);

        Task<bool> Editar(Tmodel modelo);

        Task<bool> Eliminar(Tmodel modelo);


    }
}
