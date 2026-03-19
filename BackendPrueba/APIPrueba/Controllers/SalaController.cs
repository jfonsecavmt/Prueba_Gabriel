using Microsoft.AspNetCore.Mvc;
using Modelos.DTOS;
using Servicios.Contarto;

namespace APIPrueba.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SalaController : ControllerBase
    {
        private readonly ISalaService _salaservice;

        public SalaController(ISalaService salaservice)
        {
            _salaservice = salaservice;
        }
        [HttpGet]
        public async Task<IActionResult> Consultar (int id)
        {
            var respuesta = new Response<SalaCineDTO>();
            try
            {
                respuesta.Status = true;
                respuesta.value = await _salaservice.ObtenerPorID(id);
            }
            catch (Exception ex) { 
                respuesta.Status = false;
                respuesta.msg = ex.Message;
            }

            return Ok(respuesta);
        }

    }
}
