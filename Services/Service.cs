using Supermercado.Models;
using System.Data.Entity;

namespace Supermercado.Services
{
    public class Service : DbContext
    {
        public DbSet<Producto> productos { get; set; }
        public DbSet<Usuario> usuarios { get; set; }

        public Service() : base("Supermercado") { }

        #region Métodos de producto

        public void agregarProducto(Producto producto)
        {
            productos.Add(producto);
            SaveChanges();
        }

        public List<Producto> mostrarProductos()
        {
            return productos.ToList();
        }
        public Producto buscarProducto(int id)
        {
            var productoBuscado = productos.FirstOrDefault(x => x.Id == id);
            if (productoBuscado != null)
                return productoBuscado;
            else throw new Exception("Este producto no está registrado");
        }

        public void eliminarProducto(Producto producto)
        {
            productos.Remove(producto);
            SaveChanges();
        }
        public void actualizarProducto(Producto productoActualizado)
        {
            var productoAntiguo = productos.FirstOrDefault(x => x.Id == productoActualizado.Id);
            if (productoAntiguo != null)
            {
                productoAntiguo.Nombre = productoActualizado.Nombre;
                productoAntiguo.Precio = productoActualizado.Precio;
                productoAntiguo.Marca = productoActualizado.Marca;
                SaveChanges();
            }
            else throw new Exception("Este producto no está registrado");
        }
        #endregion


        #region Métodos de usuario

        public Usuario validarLogin(string user, string pass)
        {
            var usuarioLogueado = usuarios.FirstOrDefault(u => u.User == user
            && u.Pass == pass);
            if (usuarioLogueado != null)
                return usuarioLogueado;
            else throw new Exception("Datos del inicio de sesion incorrectos");


        }
        #endregion
    }

}

