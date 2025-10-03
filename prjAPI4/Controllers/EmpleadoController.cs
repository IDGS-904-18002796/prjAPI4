using Microsoft.AspNetCore.Mvc;
using prjAPI4.Data;
using prjAPI4.Models.catEmpleados;

namespace prjAPI4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;
        public EmpleadoController(clsCatEmpleadosData empleadosData)
        {
            _objEmpleadoData = empleadosData;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<clsCatEmpleados> Lista = await _objEmpleadoData.ListaEmpleados();
            return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> Obtener(int IdEmpleado)
        {
            clsCatEmpleados objEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados pobjEmpleado)
        {
            bool respuesta = await _objEmpleadoData.CrearEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }
        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleados pobjCatEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(pobjCatEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }
        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }
    }
}
