using Microsoft.AspNetCore.Mvc;
using Modelos.DTOS;
using Modelos;
using Servicios;
using Servicios.Contarto;
using System.Security.Cryptography;
namespace APIPrueba.Controllers

{
    [ApiController]
    [Route("[controller]")]
    public class PeliculaController : ControllerBase
    {
        private readonly IPeliculaService _peliculaService;
        public PeliculaController(PeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        [HttpGet]
        [Route("Consulta")]
        public async Task<IActionResult> Consultar(string FechaPublicacion)
        {
            var respuesta = new Response<IEnumerable<PeliculaDTO>>();
            try
            {
                respuesta.Status = true;
                respuesta.value = await _peliculaService.ObtenerPorFecha(FechaPublicacion);
            }
            catch (Exception ex)
            {
                respuesta.Status = false;
                respuesta.msg = ex.Message;
            }

            return Ok(respuesta);

        }
    }
}
