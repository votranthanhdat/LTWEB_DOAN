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
    public class BANNERsController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // GET: Admin/BANNERs
        public ActionResult Index()
        {
            // Sắp xếp theo thứ tự hiển thị
            return View(db.BANNERs.OrderBy(b => b.ThuTu).ToList());
        }

        // GET: Admin/BANNERs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/BANNERs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Thêm tham số HttpPostedFileBase để nhận file ảnh từ form
        public ActionResult Create([Bind(Include = "MaBanner,TenBanner,LienKet,ThuTu,HienThi")] BANNER bANNER, HttpPostedFileBase fileAnh)
        {
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.ContentLength > 0)
                {
                    // 1. Lấy tên file
                    string fileName = Path.GetFileName(fileAnh.FileName);
                    // 2. Tạo đường dẫn lưu vào thư mục ~/Content/Images/
                    string path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    // 3. Lưu file
                    fileAnh.SaveAs(path);

                    // 4. Lưu tên file vào database
                    bANNER.HinhAnh = fileName;
                }
                else
                {
                    // Nếu không chọn ảnh thì gán ảnh mặc định hoặc báo lỗi
                    bANNER.HinhAnh = "default-banner.jpg";
                }

                db.BANNERs.Add(bANNER);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(bANNER);
        }

        // GET: Admin/BANNERs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            BANNER bANNER = db.BANNERs.Find(id);
            if (bANNER == null) return HttpNotFound();
            return View(bANNER);
        }

        // POST: Admin/BANNERs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaBanner,TenBanner,HinhAnh,LienKet,ThuTu,HienThi")] BANNER bANNER, HttpPostedFileBase fileAnh)
        {
            if (ModelState.IsValid)
            {
                // Nếu người dùng chọn ảnh mới
                if (fileAnh != null && fileAnh.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(fileAnh.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    fileAnh.SaveAs(path);
                    bANNER.HinhAnh = fileName; // Cập nhật tên ảnh mới
                }

                db.Entry(bANNER).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(bANNER);
        }

        // GET: Admin/BANNERs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            BANNER bANNER = db.BANNERs.Find(id);
            if (bANNER == null) return HttpNotFound();
            return View(bANNER);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BANNER bANNER = db.BANNERs.Find(id);
            db.BANNERs.Remove(bANNER);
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