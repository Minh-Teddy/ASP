using KTHP_6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KTHP_6.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        private Model1 db = new Model1();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(int username, string password)
        {
            var use = db.TiepViens.SingleOrDefault(acc => acc.MaTiepVien == username && acc.MatKhau == password);
            if(use == null)
            {
                ViewBag.msg = "Sai tên hoặc mật khẩu";
                return View();
            }
            else
            {
                Session["username"] = use.HoTen;
                return RedirectToAction("Index", "TiepViens");
            }
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Index", "TiepViens");
        }
    }
}