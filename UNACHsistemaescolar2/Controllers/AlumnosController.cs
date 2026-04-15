using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UNACHsistemaescolar2.Models;

namespace UNACHsistemaescolar2.Controllers
{
    public class AlumnosController : Controller
    {
        // GET: Alumnos
        public ActionResult Index()
        {
            try
            {
                using (Models.BDEscolarModel conexion = new Models.BDEscolarModel())
                {
                    var ListaAlumnos = conexion.Alumnos.ToList();
                    return View(ListaAlumnos);
                }

            }
            catch (Exception ex)
            {
                RedirectToAction("Error", "Home", new { mensaje = "Error al cargar los alumnos:" + ex.Message});
                return new EmptyResult();
                
            }
            
               
        }
        public ActionResult create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult create(Alumno alumno)
        {
            using (Models.BDEscolarModel conexion = new Models.BDEscolarModel())
            {
                if (!ModelState.IsValid)
                {
                    return View(alumno);
                }
                alumno.FechaCreaccion = DateTime.Now;
                conexion.Alumnos.Add(alumno);
                conexion.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

        }
    }
}