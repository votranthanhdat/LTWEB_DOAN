using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models; // Đảm bảo đúng namespace model của bạn
using ĐỒ_ÁN_LTWEB.Filters; // Đảm bảo đúng namespace filter AdminAuthorize

namespace ĐỒ_ÁN_LTWEB.Areas.Admin.Controllers
{
    [AdminAuthorize] // Áp dụng bảo mật cho toàn bộ controller này
    public class DONDATHANGsController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // 1. DANH SÁCH ĐƠN HÀNG
        // GET: Admin/DONDATHANGs
        public ActionResult Index()
        {
            // Lấy danh sách đơn hàng, sắp xếp ngày mới nhất lên đầu
            // Include("KHACHHANG") để hiển thị tên khách hàng thay vì ID
            var dONDATHANGs = db.DONDATHANGs.Include(d => d.KHACHHANG).OrderByDescending(d => d.NgayDat);
            return View(dONDATHANGs.ToList());
        }

        // 2. CHI TIẾT ĐƠN HÀNG (QUAN TRỌNG)
        // GET: Admin/DONDATHANGs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Lấy đơn hàng và bao gồm cả chi tiết sản phẩm bên trong
            DONDATHANG dONDATHANG = db.DONDATHANGs.Find(id);

            if (dONDATHANG == null)
            {
                return HttpNotFound();
            }
            return View(dONDATHANG);
        }

        // 3. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG
        // GET: Admin/DONDATHANGs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DONDATHANG dONDATHANG = db.DONDATHANGs.Find(id);
            if (dONDATHANG == null)
            {
                return HttpNotFound();
            }

            // Chỉ truyền data khách hàng vào ViewBag nếu cần sửa thông tin khách (thường admin chỉ sửa trạng thái)
            ViewBag.MaKH = new SelectList(db.KHACHHANGs, "MAKH", "HOTENKH", dONDATHANG.MaKH);
            return View(dONDATHANG);
        }

        // POST: Admin/DONDATHANGs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaDDH,MaKH,NgayDat,TongTien,TenNguoiNhan,DiaChiGiao,SDT_GiaoHang,EmailLienHe,TrangThaiDonHang,HinhThucTT")] DONDATHANG dONDATHANG)
        {
            if (ModelState.IsValid)
            {
                db.Entry(dONDATHANG).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaKH = new SelectList(db.KHACHHANGs, "MAKH", "HOTENKH", dONDATHANG.MaKH);
            return View(dONDATHANG);
        }

        // (Thường ta không xóa đơn hàng để lưu lịch sử, nên có thể bỏ qua Delete hoặc chỉ làm nếu cần thiết)

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        // GET: Admin/DONDATHANGs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DONDATHANG dONDATHANG = db.DONDATHANGs.Find(id);
            if (dONDATHANG == null)
            {
                return HttpNotFound();
            }
            return View(dONDATHANG);
        }

        // POST: Admin/DONDATHANGs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DONDATHANG dONDATHANG = db.DONDATHANGs.Find(id);

            // Xóa các chi tiết đơn hàng trước (nếu database không tự cascade delete)
            var chiTiets = db.CHITIET_DDH.Where(ct => ct.MaDDH == id).ToList();
            db.CHITIET_DDH.RemoveRange(chiTiets);

            // Sau đó xóa đơn hàng
            db.DONDATHANGs.Remove(dONDATHANG);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}