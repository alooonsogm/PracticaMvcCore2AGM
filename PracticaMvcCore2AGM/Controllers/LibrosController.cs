using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PracticaMvcCore2AGM.Extensions;
using PracticaMvcCore2AGM.Filters;
using PracticaMvcCore2AGM.Models;
using PracticaMvcCore2AGM.Repositories;
using System.Security.Claims;

namespace PracticaMvcCore2AGM.Controllers
{
    public class LibrosController : Controller
    {
        private RepositoryLibros repo;

        public LibrosController(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Libros> libros = await this.repo.GetLibrosAsync();
            return View(libros);
        }

        public async Task<IActionResult> LibrosPorGenero(string genero)
        {
            ViewData["GENERO"] = genero;
            List<Libros> libros = await this.repo.GetLibrosGeneroAsync(genero);
            return View(libros);
        }

        public async Task<IActionResult> Details(int id, int? idCarrito)
        {
            List<int> idsLibros;
            if (idCarrito != null)
            {
                if (HttpContext.Session.GetObject<List<int>>("IDSLIBROS") != null)
                {
                    idsLibros = HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
                }
                else
                {
                    idsLibros = new List<int>();
                }
                idsLibros.Add(idCarrito.Value);
                HttpContext.Session.SetObjetc("IDSLIBROS", idsLibros);
            }

            Libros libro = await this.repo.FindLibrosAsync(id);
            return View(libro);
        }

        public async Task<IActionResult> LibrosCarrito(int? idEliminar)
        {
            List<int> idsLibros = HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
            if (idsLibros != null)
            {
                if (idEliminar != null)
                {
                    idsLibros.Remove(idEliminar.Value);
                    if (idsLibros.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSLIBROS");
                        return View();
                    }
                    else
                    {
                        HttpContext.Session.SetObjetc("IDSLIBROS", idsLibros);
                    }
                }
                List<Libros> libros = await this.repo.GetLibroEnCarritoAsync(idsLibros);
                return View(libros);
            }
            return View();
        }

        [AuthorizeUsuarios]
        public async Task<IActionResult> Perfil()
        {
            return View();
        }

        [AuthorizeUsuarios]
        public async Task<IActionResult> HacerPedido()
        {
            string dato = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int idUsuario = int.Parse(dato);

            List<int> idsLibros = HttpContext.Session.GetObject<List<int>>("IDSLIBROS");

            await this.repo.CreatePedidoAsync(idsLibros, idUsuario);
            HttpContext.Session.Remove("IDSLIBROS");
            return RedirectToAction("PedidosUsuario", "Libros");
        }

        [AuthorizeUsuarios]
        public async Task<IActionResult> PedidosUsuario()
        {
            string dato = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int idUsuario = int.Parse(dato);
            List<VistaPedidos> pedidos = await this.repo.GetPedidosPorUsuarioAsync(idUsuario);
            return View(pedidos);
        }
    }
}
