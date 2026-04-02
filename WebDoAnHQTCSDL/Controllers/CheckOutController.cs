using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;
using System.Data.Entity;

namespace WebDoAnHQTCSDL.Controllers
{
    public class CheckOutController : Controller
    {
        private DBEntities db = new DBEntities();
        private const string CART_SESSION = "CART_SESSION";

        // Hàm lấy giỏ hàng từ Session
        private List<ChiTietGioHang> LayGioHang()
        {
            return Session[CART_SESSION] as List<ChiTietGioHang> ?? new List<ChiTietGioHang>();
        }

        [Route("Checkout/Index")]
        //
        // GET: /CheckOut/
        public ActionResult Index()
        {
            var cartItems = LayGioHang();

            if (cartItems.Count == 0)
            {
                TempData["ThongBaoLoi"] = "Giỏ hàng của bạn rỗng! Không thể thanh toán.";
                return RedirectToAction("Cart_GUI", "Cart");
            }

            var tongTienHang = cartItems.Sum(item => item.ThanhTien);

            var model = new CheckoutViewModel
            {
                CartItems = cartItems,
                TongTienHang = tongTienHang,
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult DatHang(CheckoutViewModel model)
        {
            var cartItems = LayGioHang();

            if (cartItems.Count == 0)
            {
                ModelState.AddModelError("", "Giỏ hàng rỗng. Vui lòng thêm sản phẩm.");
                // PHẢI NẠP LẠI CART ITEMS DÙ RỖNG ĐỂ TRÁNH NULL REFERENCE NẾU VIEW CÓ LOGIC KHÁC
                model.CartItems = cartItems;
                model.TongTienHang = 0;
                return View("Index", model); // Giả sử View là Index
            }

            if (!ModelState.IsValid)
            {
                // =======================================================
                // 💡 BƯỚC QUAN TRỌNG: GÁN LẠI CartItems, TongTienHang, TongThanhToan
                // =======================================================
                model.CartItems = cartItems;
                model.TongTienHang = cartItems.Sum(i => i.ThanhTien);

                return View("Index", model); // Giả sử View là Index
            }

            // ====== LẤY VÀ XỬ LÝ DỮ LIỆU KHÁCH HÀNG (Giữ nguyên) ======
            int? maKhachHang = null;
            if (Session["UserID"] != null)
            {
                maKhachHang = (int)Session["UserID"];
            }

            if (maKhachHang.HasValue && string.IsNullOrEmpty(model.HoTenNguoiNhan))
            {
                var khachHang = db.KhachHang.Find(maKhachHang.Value);
                if (khachHang != null)
                {
                    model.HoTenNguoiNhan = khachHang.HoTen;
                    model.DienThoai = khachHang.DienThoai;
                }
            }

            // BẮT ĐẦU VỚI TRANSACTION để đảm bảo mọi thứ thành công hoặc rollback
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // ====== TẠO ĐƠN HÀNG ======
                    var donHangMoi = new DonHang
                    {
                        MaKH = maKhachHang,
                        NgayDat = DateTime.Now,
                        DiaChiGiao = model.DiaChiGiao,
                        TongTien = model.TongThanhToan,
                        PhuongThucThanhToan = model.PhuongThucThanhToan,
                        TrangThaiThanhToan = false,
                        TrangThaiDonHang = 0,
                        GhiChu = model.GhiChu,
                        TenNguoiNhan = model.HoTenNguoiNhan,
                        DienThoaiNguoiNhan = model.DienThoai
                    };

                    db.DonHang.Add(donHangMoi);

                    // =======================================================
                    // 💡 BƯỚC SỬA LỖI QUAN TRỌNG: LƯU TRƯỚC ĐỂ CÓ MaDonHang
                    // =======================================================
                    db.SaveChanges();

                    // Sau khi SaveChanges, donHangMoi.MaDonHang ĐÃ CÓ GIÁ TRỊ TỰ TĂNG
                    int maDonHang = donHangMoi.MaDonHang;

                    // ====== CHI TIẾT ĐƠN HÀNG ======
                    foreach (var item in cartItems)
                    {
                        // CẬP NHẬT TỒN KHO TRƯỚC KHI TẠO CHI TIẾT (Nếu cần)
                        // var sanPham = db.SanPham.Find(item.MaSanPham);
                        // if (sanPham != null) { sanPham.SoLuongTon -= item.SoLuong; }

                        db.ChiTietDonHang.Add(new ChiTietDonHang
                        {
                            MaDonHang = maDonHang, // <-- ID ĐÃ HỢP LỆ
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGia = item.GiaBan,
                            ThanhTien = item.ThanhTien
                        });
                    }

                    db.SaveChanges(); // Lưu tất cả ChiTietDonHang

                    transaction.Commit(); // Hoàn thành Transaction

                    // Xóa Session giỏ hàng
                    Session.Remove(CART_SESSION);

                    return RedirectToAction("DatHangThanhCong",
                        new { maDH = maDonHang, pttt = model.PhuongThucThanhToan });
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi (lỗi DB, lỗi tồn kho,...) thì rollback
                    transaction.Rollback();

                    // Xử lý thông báo lỗi (ví dụ: lỗi tồn kho)
                    ModelState.AddModelError("", "Đặt hàng thất bại. Vui lòng thử lại. Chi tiết: " + ex.Message);

                    // Nạp lại dữ liệu giỏ hàng để trả về View
                    model.CartItems = cartItems;
                    model.TongTienHang = cartItems.Sum(i => i.ThanhTien);
                    return View("Index", model);
                }
            }
        }

        // GET: /Checkout/DatHangThanhCong (Trang xác nhận đơn hàng)
        public ActionResult DatHangThanhCong(int maDH, string pttt)
        {
            var donHang = db.DonHang
                .Include(dh => dh.ChiTietDonHang.Select(ct => ct.SanPham)) 
                .SingleOrDefault(dh => dh.MaDonHang == maDH);

            if (donHang == null) return HttpNotFound();

            ViewBag.PhuongThuc = pttt;
            ViewBag.IsChuyenKhoan = (pttt == "Chuyển khoản");
            return View(donHang);
        }
    }
}