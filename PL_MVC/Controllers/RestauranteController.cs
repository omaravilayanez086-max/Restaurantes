
using BL;

using Microsoft.AspNetCore.Mvc;

namespace PL_MVC.Controllers
{
    public class RestauranteController : Controller
    {
        private readonly IRestaurante _context;

        public RestauranteController(IRestaurante context)
        {
            _context = context;
        }



        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _context.GetAll();
            ML.Restaurante restaurante = new ML.Restaurante();
             if (result.Correct)
            {
                restaurante.Restaurantes = result.Objects.ToList();
            }
            else
            {
                restaurante.Restaurantes = new List<object>();

            }

            return View(restaurante);
        }

        [HttpGet]
        public IActionResult Form(int? IdRestaurante)
        {
            ML.Restaurante restaurante = new ML.Restaurante();

            if (IdRestaurante.HasValue)
            {
                var result = _context.GetById(IdRestaurante.Value);
                if (result.Correct)
                {
                    restaurante = (ML.Restaurante)result.Object;
                }
            }

            return View(restaurante);
        }

        [HttpPost]
        public IActionResult Form(ML.Restaurante restaurante, IFormFile inptFileImagen)
        {
            if (inptFileImagen != null && inptFileImagen.Length > 0)
            {
                restaurante.Imagen = ConvertirAArrayBytes(inptFileImagen);
            }

            if (restaurante.IdRestaurante == 0)
            {
                var result = _context.Add(restaurante);
            }
            else
            {
                var result = _context.Update(restaurante);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Delete(int IdRestaurante)
        {
            var result = _context.Delete(IdRestaurante);
            return RedirectToAction("GetAll");
        }

        public byte[] ConvertirAArrayBytes(IFormFile archivo)
        {
            using (var stream = new MemoryStream())
            {
                archivo.CopyTo(stream);
                return stream.ToArray();
            }
        }
    }
}
