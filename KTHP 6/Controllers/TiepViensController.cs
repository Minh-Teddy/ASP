using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using KTHP_6.Models;

namespace KTHP_6.Controllers
{
    public class TiepViensController : Controller
    {
        private Model1 db = new Model1();
        public PartialViewResult ListTiepVien()
        {
            return PartialView(db.BoPhans.ToList());
        }
        [Route("TiepVienByBoPhan/{id}")]
        public ActionResult TiepVienByBoPhan(int id)
        {
            var tv = db.TiepViens.Where(s => s.MaTiepVien == id);
            return View(tv);
        }

        // GET: TiepViens
        public ActionResult Index()
        {
            var tiepViens = db.TiepViens.Include(t => t.ChuyenBay);
            return View(tiepViens.ToList());
        }

        // GET: TiepViens/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TiepVien tiepVien = db.TiepViens.Find(id);
            if (tiepVien == null)
            {
                return HttpNotFound();
            }
            return View(tiepVien);
        }

        // GET: TiepViens/Create
        public ActionResult Create()
        {
            ViewBag.MaChuyenBay = new SelectList(db.ChuyenBays, "MaChuyenBay", "TenChuyenBay");
            return View();
        }

        // POST: TiepViens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]       
        public ActionResult Create(TiepVien tiepVien)
        {
            try
            {
                db.TiepViens.Add(tiepVien);
                db.SaveChanges();
                return Json(new { result = true, JsonRequestBehavior.AllowGet });
            }        
            catch(Exception ex) 
            {
                return Json(new { result = false, error = ex.Message });
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create([Bind(Include = "MaTiepVien,HoTen,MatKhau,NgaySinh,GioiTinh,SoDienThoai,MaChuyenBay")] TiepVien tiepVien)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        db.TiepViens.Add(tiepVien);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    ViewBag.MaChuyenBay = new SelectList(db.ChuyenBays, "MaChuyenBay", "TenChuyenBay", tiepVien.MaChuyenBay);
        //    return View(tiepVien);
        //}

        // GET: TiepViens/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TiepVien tiepVien = db.TiepViens.Find(id);
            if (tiepVien == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaChuyenBay = new SelectList(db.ChuyenBays, "MaChuyenBay", "TenChuyenBay", tiepVien.MaChuyenBay);
            return View(tiepVien);
        }

        // POST: TiepViens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaTiepVien,HoTen,MatKhau,NgaySinh,GioiTinh,SoDienThoai,MaChuyenBay")] TiepVien tiepVien)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tiepVien).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaChuyenBay = new SelectList(db.ChuyenBays, "MaChuyenBay", "TenChuyenBay", tiepVien.MaChuyenBay);
            return View(tiepVien);
        }

        // GET: TiepViens/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TiepVien tiepVien = db.TiepViens.Find(id);
            if (tiepVien == null)
            {
                return HttpNotFound();
            }
            return View(tiepVien);
        }

        // POST: TiepViens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TiepVien tiepVien = db.TiepViens.Find(id);
            db.TiepViens.Remove(tiepVien);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
