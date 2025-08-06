using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AssetTrail_v1.Controllers
{
    public class UserAccountController : Controller
    {
        // GET: userAccount
        public ActionResult login()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

    }
}