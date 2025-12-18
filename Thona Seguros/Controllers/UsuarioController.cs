using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Thona_Seguros.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: Usuario
        public ActionResult Index()
        {
            ML.Result result = new ML.Result();
            ML.Usuario usuario = new ML.Usuario();
            result = BL.Usuario.GetAll();
            if (result.Correct) {
                usuario.usuarios = result.Objects;
                return View(usuario);
            }

            return View();
        }
        [HttpGet]
        public ActionResult Form() { 


        return View();
        }

        [HttpPost]
        public ActionResult Form(ML.Usuario usuario)
        
        {
            ML.Result result = new ML.Result();

            result = BL.Usuario.Add(usuario);
            if (result.Correct) {
                return RedirectToAction("Index");
            }
            return View(usuario);
        }
    }
}