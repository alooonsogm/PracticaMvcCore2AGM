using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2AGM.Data;
using PracticaMvcCore2AGM.Models;
using System;

namespace PracticaMvcCore2AGM.Repositories
{
    public class RepositoryLibros
    {
        private LibrosContext context;

        public RepositoryLibros(LibrosContext context)
        {
            this.context = context;
        }

        public async Task<List<Libros>> GetLibrosAsync()
        {
            var consulta = from datos in this.context.Libros select datos;
            return await consulta.ToListAsync();
        }

        public async Task<List<string>> GetGenerosAsync()
        {
            var consulta = from datos in this.context.Generos select datos.Nombre;
            return await consulta.ToListAsync();
        }
        public async Task<int> GetIdGeneroAsync(string genero)
        {
            var consulta = from datos in this.context.Generos where datos.Nombre == genero select datos.IdGenero;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<List<Libros>> GetLibrosGeneroAsync(string genero)
        {
            int idGenero = await this.GetIdGeneroAsync(genero);
            var consulta = from datos in this.context.Libros where datos.IdGenero == idGenero select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Libros> FindLibrosAsync(int idLibro)
        {
            var consulta = from datos in this.context.Libros where datos.IdLibro == idLibro select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<List<Libros>> GetLibroEnCarritoAsync(List<int> idsLibros)
        {
            var consulta = from datos in this.context.Libros where idsLibros.Contains(datos.IdLibro) select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Usuarios> LogInUsuariosAsync(string email, string password)
        {
            Usuarios user = await this.context.Usuarios.FirstOrDefaultAsync(x => x.Email == email && x.Pass == password);
            return user;
        }

        private async Task<int> GetMaxIdPedidoAsync()
        {
            if (this.context.Pedido.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Pedido.MaxAsync(z => z.IdPedido) + 1;
            }
        }
        private async Task<int> GetMaxIdFacturaAsync()
        {
            if (this.context.Pedido.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Pedido.MaxAsync(z => z.IdFactura) + 1;
            }
        }

        public async Task CreatePedidoAsync(List<int> idsLibros, int idUsuario)
        {
            int maxidPedidos = await GetMaxIdPedidoAsync();
            int maxidFactura = await GetMaxIdFacturaAsync();

            for (int x = 0; x < idsLibros.Count; x++)
            {
                Pedido pedido = new Pedido();
                pedido.IdPedido = maxidPedidos;
                pedido.IdFactura = maxidFactura;
                pedido.Fecha = DateTime.Now;
                pedido.IdLibro = idsLibros[x];
                pedido.IdUsuario = idUsuario;
                pedido.Cantidad = 1;
                maxidPedidos++;
                await this.context.Pedido.AddAsync(pedido);
            }
            await this.context.SaveChangesAsync();
        }

        public async Task<List<VistaPedidos>> GetPedidosPorUsuarioAsync(int idUsuario)
        {
            var consulta = from datos in this.context.VistaPedidos where datos.IdUsuario == idUsuario select datos;
            return await consulta.ToListAsync();
        }
    }
}
