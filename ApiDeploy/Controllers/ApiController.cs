using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BL;

namespace ApiDeploy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestauranteController : ControllerBase
    {
        private readonly IRestaurante _context;

        public RestauranteController(IRestaurante context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        [Authorize(Roles = "Usuario,Administrador")]
        public IActionResult GetAll()
        {
            var result = _context.GetAll();
            return result.Correct ? Ok(result.Objects) : BadRequest(result.ErrorMessage);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Add([FromBody] ML.Restaurante restaurante)
        {
            var result = _context.Add(restaurante);
            return result.Correct ? Ok("Agregado correctamente") : BadRequest(result.ErrorMessage);
        }

        [HttpPut("Update")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Update([FromBody] ML.Restaurante restaurante)
        {
            var result = _context.Update(restaurante);
            return result.Correct ? Ok("Actualizado correctamente") : BadRequest(result.ErrorMessage);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            var result = _context.Delete(id);
            return result.Correct ? Ok("Eliminado correctamente") : BadRequest(result.ErrorMessage);
        }

        [HttpGet("GetById/{id}")]
        [Authorize(Roles = "Usuario,Administrador")]
        public IActionResult GetById(int id)
        {
            var result = _context.GetById(id);
            return result.Correct ? Ok(result.Object) : NotFound(result.ErrorMessage);
        }
    }
}
