using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace web_DOAN.Controllers
{
    public class DoAnController : Controller
    {
        // GET: DoAn
        public ActionResult TuyenDung()
        {
            return View();
        }
    }
}