using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;

namespace WebDoAnHQTCSDL.Controllers
{
    public class ProfileController : Controller
    {
        private DBEntities db = new DBEntities();

        // 1. Xem thông tin cá nhân
        public ActionResult ThongTinCaNhan()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            int maKH = (int)Session["UserID"];
            var kh = db.KhachHang.Find(maKH);
            return View(kh);
        }

        // 2. Cập nhật thông tin cá nhân
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatThongTin(KhachHang kh)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            try
            {
                var user = db.KhachHang.Find(Session["UserID"]);
                if (user != null)
                {
                    user.HoTen = kh.HoTen;
                    user.DienThoai = kh.DienThoai;
                    user.DiaChi = kh.DiaChi;
                    user.NgaySinh = kh.NgaySinh;
                    user.GioiTinh = kh.GioiTinh;
                    // Không cho sửa Email/Tài khoản ở đây để tránh lỗi logic

                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";

                    // Cập nhật lại Session tên nếu có đổi
                    Session["UserName"] = user.HoTen;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi cập nhật: " + ex.Message;
            }
            return RedirectToAction("ThongTinCaNhan");
        }

        // 3. Xem lịch sử đơn hàng
        public ActionResult LichSuDonHang()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            int maKH = (int)Session["UserID"];

            // Lấy danh sách đơn hàng của khách, sắp xếp mới nhất lên đầu
            var listDonHang = db.DonHang
                                .Where(d => d.MaKH == maKH)
                                .OrderByDescending(d => d.NgayDat)
                                .ToList();
            return View(listDonHang);
        }

        // 4. Xem chi tiết 1 đơn hàng cụ thể
        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            var donHang = db.DonHang.Find(id);

            // Bảo mật: Chỉ xem được đơn của chính mình
            if (donHang == null || donHang.MaKH != (int)Session["UserID"])
            {
                return RedirectToAction("LichSuDonHang");
            }

            return View(donHang);
        }
    }
}