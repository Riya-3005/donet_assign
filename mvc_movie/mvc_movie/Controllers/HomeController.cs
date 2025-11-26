using mvc_movie.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvc_movie.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult entermarks()
        {
            return View();
        }

        [HttpPost]
        public ActionResult entermarks(studentmarksviewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(model);

                model.Marks.Total = model.Marks.Sub1_Marks + model.Marks.Sub2_Marks + model.Marks.Sub3_Marks;
                model.Marks.Percentage = model.Marks.Total / 3.0;

               
                if (model.Marks.Sub1_Marks >= 35 && model.Marks.Sub2_Marks >= 35 && model.Marks.Sub3_Marks >= 35)
                    model.Marks.Result = "Pass";
                else
                    model.Marks.Result = "Fail";

                return View("Result", model);
            }
            return View("result", model);
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}