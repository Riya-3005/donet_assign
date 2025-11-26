using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication12.Models;

namespace WebApplication12.Controllers
{
    public class HealthController : Controller
    {
        // GET: Health
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Input(Patient patient, doctorcs doctor, report report)
        {
            if (ModelState.IsValid)
            {
         
                report.result = (report.bp > 140 || report.sugar > 140) ? "Abnormal" : "Normal";

               
                ViewBag.Patient = patient;
                ViewBag.Doctor = doctor;
                ViewBag.Report = report;

                return View("Result");
            }
            return View();
        }
    }
}