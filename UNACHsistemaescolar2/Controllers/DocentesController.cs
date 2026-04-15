using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using UNACHsistemaescolar2.Models;

namespace UNACHsistemaescolar2.Controllers
{
    public class DocentesController : Controller
    {
        // GET: Docentes
        public ActionResult Index()
        {
            try
            {
                using (BDEscolarModel conexion = new BDEscolarModel())
                {

                    var listaDocentes = conexion.Profesores.ToList();
                    return View(listaDocentes);
                }
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "Home", new { mensaje = "Error al cargar los docentes: " + ex.Message });
            }
        }


        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]

        public ActionResult Create(Profesore docente)
        {
            
            
                using (Models.BDEscolarModel conexion = new Models.BDEscolarModel())
                {
                    if (!ModelState.IsValid)
                    {
                        return View(docente);
                    }
                    docente.FechaCreaccion = DateTime.Now;
                    conexion.Profesores.Add(docente);


                    conexion.SaveChanges();

                    return RedirectToAction(nameof(Index));
                }
            
        }
    }
}


