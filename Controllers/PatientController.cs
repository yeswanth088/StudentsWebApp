using Microsoft.AspNetCore.Mvc;
using WiproWeb.Dal;
using WiproWeb.Models;

namespace WiproWeb.Controllers
{
    public class PatientController:Controller
    {
        private readonly Crud _context;
        public PatientController(Crud context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Patient> p=_context.GetP();
            
            return View(p);

        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Patient p) {
            _context.AddP(p);
            return RedirectToAction("Index");
        }
       public IActionResult Edit(int id)
        {
            Patient p = _context.Getby_id(id);
            return View(p);
        }
        [HttpPost]
        public IActionResult Edit(Patient p)
        {
            _context.UpdateP(p);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) { 
        
           _context.DeleteP(id);
            return View();
        
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteM(int id)
        {

            TempData["Message"]=_context.DeleteP(id);
            return RedirectToAction("Index");

        }


    }
}
