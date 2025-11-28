using ĐỒ_ÁN_LTWEB.Filters;
using ĐỒ_ÁN_LTWEB.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity; // Entity Framework
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Areas.Admin.Controllers
{
    // 1. SỬA LỖI: Đưa AdminAuthorize lên đầu Class
    [AdminAuthorize]
    public class LOAIHANGsController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // GET: Admin/LOAIHANGs
        public ActionResult Index()
        {
            return View(db.LOAIHANGs.ToList());
        }

        // GET: Admin/LOAIHANGs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LOAIHANG lOAIHANG = db.LOAIHANGs.Find(id);
            if (lOAIHANG == null)
            {
                return HttpNotFound();
            }
            return View(lOAIHANG);
        }

        // GET: Admin/LOAIHANGs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/LOAIHANGs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MALOAI,TENLOAI")] LOAIHANG lOAIHANG)
        {
            if (ModelState.IsValid)
            {
                db.LOAIHANGs.Add(lOAIHANG);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(lOAIHANG);
        }

        // GET: Admin/LOAIHANGs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LOAIHANG lOAIHANG = db.LOAIHANGs.Find(id);
            if (lOAIHANG == null)
            {
                return HttpNotFound();
            }
            return View(lOAIHANG);
        }

        // POST: Admin/LOAIHANGs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MALOAI,TENLOAI")] LOAIHANG lOAIHANG)
        {
            if (ModelState.IsValid)
            {
                // 2. SỬA LỖI: Gọi rõ namespace System.Data.Entity để tránh nhầm lẫn
                db.Entry(lOAIHANG).State = System.Data.Entity.EntityState.Modified;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(lOAIHANG);
        }

        // GET: Admin/LOAIHANGs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LOAIHANG lOAIHANG = db.LOAIHANGs.Find(id);
            if (lOAIHANG == null)
            {
                return HttpNotFound();
            }
            return View(lOAIHANG);
        }

        // POST: Admin/LOAIHANGs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LOAIHANG lOAIHANG = db.LOAIHANGs.Find(id);
            db.LOAIHANGs.Remove(lOAIHANG);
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