using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Modelos;
using Modelos.DTOS;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Servicios.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            #region Pelicula
            CreateMap<Pelicula, PeliculaDTO>();
            CreateMap<PeliculaDTO, Pelicula>();
            #endregion

            #region SalaCine
            CreateMap<SalaCine, SalaCineDTO>();
            CreateMap<SalaCineDTO, SalaCine>();
            #endregion

            #region PeliculaSala
            CreateMap<PeliculaSala, PeliculaSalaDTO>().ReverseMap();
            #endregion

        }
    }
}
