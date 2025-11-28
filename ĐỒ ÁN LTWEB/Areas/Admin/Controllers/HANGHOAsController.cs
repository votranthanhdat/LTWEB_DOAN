using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.Filters;

namespace ĐỒ_ÁN_LTWEB.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class HANGHOAsController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        public ActionResult Index()
        {
            var hANGHOAs = db.HANGHOAs.Include(h => h.LOAIHANG).Include(h => h.NHASANXUAT);
            return View(hANGHOAs.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            HANGHOA hANGHOA = db.HANGHOAs.Find(id);
            if (hANGHOA == null) return HttpNotFound();
            return View(hANGHOA);
        }

        public ActionResult Create()
        {
            ViewBag.MALOAI = new SelectList(db.LOAIHANGs, "MALOAI", "TENLOAI");
            ViewBag.MANSX = new SelectList(db.NHASANXUATs, "MANSX", "TENNSX");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        // Thêm TrangThai vào Bind
        public ActionResult Create([Bind(Include = "MAHG,TENHG,DVT,SOLUONGTON,GIABAN,HINHANH,MALOAI,MANSX,TrangThai")] HANGHOA hANGHOA, HttpPostedFileBase UploadImage)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (UploadImage != null && UploadImage.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(UploadImage.FileName);
                        string path = Server.MapPath("~/Content/Images/" + filename);
                        UploadImage.SaveAs(path);
                        hANGHOA.HINHANH = filename;
                    }
                    else
                    {
                        hANGHOA.HINHANH = "no-image.png";
                    }

                    // Mặc định nếu không chọn thì là true (Đang kinh doanh)
                    if (hANGHOA.TrangThai == null) hANGHOA.TrangThai = true;

                    db.HANGHOAs.Add(hANGHOA);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.MALOAI = new SelectList(db.LOAIHANGs, "MALOAI", "TENLOAI", hANGHOA.MALOAI);
            ViewBag.MANSX = new SelectList(db.NHASANXUATs, "MANSX", "TENNSX", hANGHOA.MANSX);
            return View(hANGHOA);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            HANGHOA hANGHOA = db.HANGHOAs.Find(id);
            if (hANGHOA == null) return HttpNotFound();

            ViewBag.MALOAI = new SelectList(db.LOAIHANGs, "MALOAI", "TENLOAI", hANGHOA.MALOAI);
            ViewBag.MANSX = new SelectList(db.NHASANXUATs, "MANSX", "TENNSX", hANGHOA.MANSX);
            return View(hANGHOA);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        // Thêm TrangThai vào tham số
        public ActionResult Edit(HANGHOA hANGHOA, HttpPostedFileBase UploadImage)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var sp = db.HANGHOAs.Find(hANGHOA.MAHG);

                    sp.TENHG = hANGHOA.TENHG;
                    sp.MALOAI = hANGHOA.MALOAI;
                    sp.MANSX = hANGHOA.MANSX;
                    sp.DVT = hANGHOA.DVT;
                    sp.SOLUONGTON = hANGHOA.SOLUONGTON;
                    sp.GIABAN = hANGHOA.GIABAN;
                    sp.TrangThai = hANGHOA.TrangThai; // Cập nhật trạng thái

                    if (UploadImage != null && UploadImage.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(UploadImage.FileName);
                        string path = Server.MapPath("~/Content/Images/" + filename);
                        UploadImage.SaveAs(path);
                        sp.HINHANH = filename;
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            ViewBag.MALOAI = new SelectList(db.LOAIHANGs, "MALOAI", "TENLOAI", hANGHOA.MALOAI);
            ViewBag.MANSX = new SelectList(db.NHASANXUATs, "MANSX", "TENNSX", hANGHOA.MANSX);
            return View(hANGHOA);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            HANGHOA hANGHOA = db.HANGHOAs.Find(id);
            if (hANGHOA == null) return HttpNotFound();
            return View(hANGHOA);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            HANGHOA hANGHOA = db.HANGHOAs.Find(id);
            db.HANGHOAs.Remove(hANGHOA);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}