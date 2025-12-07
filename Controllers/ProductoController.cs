using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supermercado.Models;
using Supermercado.Services;

namespace Supermercado.Controllers
{
    public class ProductoController : Controller
    {
        private Service service;

        public ProductoController()
        {
            service = new Service();
        }


        // GET: ProductoController
        public ActionResult Index()
        {
            var model = service.mostrarProductos();
            return View(model);
        }


        // GET: ProductoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            try
            {
                if (ModelState.IsValid) { 
                    service.agregarProducto(producto);
                    return RedirectToAction("Index");
                }
            }
            catch  { }
            return View();
        }

        // GET: ProductoController/Edit/5
        public ActionResult Edit(int id)
        {
            var productoBuscado = service.buscarProducto(id);
            return View(productoBuscado);
        }

        // POST: ProductoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Producto productoActualizado)
        {
            try
            {
                if (ModelState.IsValid) {
                    service.actualizarProducto(productoActualizado);
                    return RedirectToAction("Index");
                }
            }
            catch {}
            return View();
        }

        // GET: ProductoController/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                var productoBuscado = service.buscarProducto(id);
                service.eliminarProducto(productoBuscado);
                return RedirectToAction("Index");
            }
            catch (Exception){  }
            return View();
        }
    }
}
