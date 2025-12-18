using BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Thona_Seguros.Controllers
{
    public class DireccionController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {    
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Index(int cp)
        {
            ML.Direccion direccion = new ML.Direccion();

            ML.Result result = await BL.Direccion.GetByCP(cp);
            if (result.Correct)
            {
                direccion = (ML.Direccion)result.Object;
            }

            return View(direccion);
        }
 
    }
}