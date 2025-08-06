using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RPADS.Controllers
{
    public class TDNController : Controller
    {
        // GET: TDN
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult NewTDN()
        {
            return View();
        }
    }
}