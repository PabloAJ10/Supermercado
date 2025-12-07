using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supermercado.Services;
/*Este Trabajo fue hecho por José Pablo Amador Jiménez un saludo a quien lo use*/
namespace Supermercado.Controllers
{
    public class UsuarioController : Controller
    {
        private Service service;

        public UsuarioController()
        {
            this.service = new Service();
        }

        // GET: UsuarioController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UsuarioController/LOGIN
        public ActionResult Login()
        {
            return View();
        }

        // POST: UsuarioControllercs/LOGIN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string user, string pass)
        {

            try
            {
                var UsuarioLoguedo = service.validarLogin(user, pass);
                HttpContext.Session.SetString("NombreUsuario", UsuarioLoguedo.Nombre);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }

        }

        // GET: UsuarioControllercs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioControllercs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuarioControllercs/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UsuarioControllercs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuarioControllercs/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsuarioControllercs/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
