using Microsoft.AspNetCore.Mvc;
using ZapasPracticasJST.Models;
using ZapasPracticasJST.Repositories;

namespace ZapasPracticasJST.Controllers
{
    public class ZapatillasController: Controller
    {
        private RepositoryZapatillas repo;

        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Zapatillas()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync();
            return View(zapatillas);
        }

        public async Task<IActionResult> DetallesZapatilla(int idzapatilla)
        {
            Zapatilla zapatilla = await this.repo.FindZapatillaAsync(idzapatilla);
            return View(zapatilla);
        }

        public async Task<IActionResult> PaginacionImagenesZapatilla(int idproducto, int? posicion)
        {

            if (posicion == null)
            {
                posicion = 1;
            }

            ModelZapatillaImagen model = await this.repo.GetImagenFromZapatillaAsync(idproducto, posicion.Value);

            if (model == null)
            {
                return NotFound();
            }

            int siguiente = posicion.Value + 1;
            if (siguiente > model.Registros)
            {
                siguiente = model.Registros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["REGISTROS"] = model.Registros;
            ViewData["IDPRODUCTO"] = idproducto;
            ViewData["ULTIMO"] = model.Registros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["PRIMERO"] = 1;
            ViewData["POSICION"] = posicion.Value;

            return PartialView("_ImagenesPartial", model);
        }
    }
}
