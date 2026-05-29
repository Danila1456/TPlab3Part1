using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace lab3.Controllers
{
    public class MyHomeController : Controller
    {
        // GET: Home/MyIndex (форма для ввода)
        public ActionResult MyIndex()
        {
            return View();
        }

        // POST: MyHome/MyIndex (обработка данных)
        [HttpPost]
        public ActionResult MyIndex(string id, string name, string brand, int? year, bool isAvailable, string processor)
        {
            // Проверка, что числовой идентификатор не пустой
            if (!string.IsNullOrEmpty(id) && id != "0")
            {
                // Получаем данные из Request.Form
                string ram = Request.Form["ram"];
                string storage = Request.Form["storage"];

                // Передаём данные через ViewBag
                ViewBag.ComputerId = id;
                ViewBag.Name = name;
                ViewBag.Brand = brand;
                ViewBag.Year = year;
                ViewBag.IsAvailable = isAvailable;
                ViewBag.Processor = processor;
                ViewBag.RAM = ram;
                ViewBag.Storage = storage;

                return View("Result");
            }
            else
            {
                // Перенаправление снова на метод MyIndex 
                return RedirectToAction("MyIndex");
            }
        }
    }
}