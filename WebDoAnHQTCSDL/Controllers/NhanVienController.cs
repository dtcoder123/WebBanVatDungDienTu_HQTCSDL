using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;

namespace WebDoAnHQTCSDL.Controllers
{
    public class NhanVienController : Controller
    {
        private const int TRANG_THAI_DANG_CHO = 0;
        private DBEntities db = new DBEntities();

        // --- TRANG CHỦ ---
        [Route("NhanVien/TrangChu")]
        public ActionResult TrangChu()
        {
            return View();
        }

        // --- QUẢN LÝ KHO (Tra cứu sản phẩm) ---
        [Route("NhanVien/QuanLyKho")]
        public ActionResult QuanLyKho(string searchTerm)
        {
            int id;
            var productsQuery = db.SanPham.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                if (int.TryParse(searchTerm, out id))
                {
                    // Tìm theo ID hoặc Tên
                    productsQuery = productsQuery.Where(p =>
                        p.TenSanPham.Contains(searchTerm) ||
                        p.MaSanPham == id
                    );
                }
                else
                {
                    // Tìm theo Tên
                    productsQuery = productsQuery.Where(p => p.TenSanPham.Contains(searchTerm));
                }
                ViewBag.SearchTerm = searchTerm;
            }

            var productList = productsQuery.ToList();

            // Tính toán số lượng (Logic hiển thị cho nhân viên kiểm hàng)
            foreach (var sanPham in productList)
            {
                sanPham.TotalStock = sanPham.SoLuongTon ?? 0;
                sanPham.TotalOrdered = 0; 
            }

            return View(productList);
        }

        // --- QUẢN LÝ ĐƠN HÀNG (Nhiệm vụ chính của nhân viên) ---

        // 1. Danh sách đơn hàng cần xử lý
        public ActionResult DonHangDangCho()
        {
            var donHangDangCho = db.DonHang
                .Include(dh => dh.KhachHang)
                .Where(dh => dh.TrangThaiDonHang == TRANG_THAI_DANG_CHO)
                .OrderByDescending(dh => dh.NgayDat)
                .ToList();

            ViewBag.TrangThaiHienTai = "Đơn hàng chờ xử lý";
            return View(donHangDangCho);
        }

        // 2. Chi tiết đơn hàng
        public ActionResult ChiTietDonHang(int? maDH)
        {
            if (maDH == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var donHang = db.DonHang
                .Include(dh => dh.KhachHang)
                .Include(dh => dh.ChiTietDonHang.Select(ct => ct.SanPham))
                .SingleOrDefault(dh => dh.MaDonHang == maDH);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Map trạng thái để hiển thị view
            string trangThaiText = "";
            switch(donHang.TrangThaiDonHang)
            {
                case 0: trangThaiText = "Đang chờ"; break;
                case 1: trangThaiText = "Đã xác nhận"; break;
                case 2: trangThaiText = "Đang giao"; break;
                case 3: trangThaiText = "Hoàn tất"; break;
                case 4: trangThaiText = "Đã hủy"; break;
                default: trangThaiText = "Khác"; break;
            }
            ViewBag.TrangThaiDonHang = trangThaiText;

            return View(donHang);
        }

        // 3. Cập nhật trạng thái (Duyệt đơn, Giao hàng...)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatTrangThai(int maDH, int trangThaiMoi)
        {
            var donHang = db.DonHang.SingleOrDefault(dh => dh.MaDonHang == maDH);

            if (donHang == null)
            {
                TempData["ThongBaoLoi"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("DonHangDangCho");
            }

            // Logic kiểm tra quyền hạn (Optional): Ví dụ nhân viên không được phép Hủy đơn đã thanh toán, v.v.
            donHang.TrangThaiDonHang = trangThaiMoi;

            db.SaveChanges();

            TempData["ThongBaoThanhCong"] = "Cập nhật trạng thái đơn hàng thành công!";
            return RedirectToAction("ChiTietDonHang", new { maDH = maDH });
        }

        // 4. Lịch sử tất cả đơn hàng
        [Route("NhanVien/QuanLyTatCaDonHang")]
        public ActionResult QuanLyTatCaDonHang(int? trangThaiLoc)
        {
            var query = db.DonHang.Include(dh => dh.KhachHang).AsQueryable();
            string tieuDe = "Tất Cả Đơn Hàng";

            if (trangThaiLoc.HasValue)
            {
                query = query.Where(dh => dh.TrangThaiDonHang == trangThaiLoc.Value);
                tieuDe = "Đơn Hàng Trạng Thái " + trangThaiLoc.Value;
            }

            var donHangList = query.OrderByDescending(dh => dh.NgayDat).ToList();

            ViewBag.TrangThaiHienTai = tieuDe;
            ViewBag.TrangThaiMap = new Dictionary<int, string>
            {
                { 0, "Đang Chờ" },
                { 1, "Đã Xác Nhận" },
                { 2, "Đang Giao Hàng" },
                { 3, "Giao Hàng Thành Công" },
                { 4, "Đã Hủy" }
            };

            return View(donHangList);
        }

        // --- THỐNG KÊ (Nếu nhân viên được phép xem doanh số) ---
        // Nếu nhân viên chỉ được xem doanh số cá nhân, cần sửa lại query.
        // Dưới đây giữ nguyên logic xem tổng như Admin.
        [Route("NhanVien/ThongKe")]
        public ActionResult ThongKe()
        {
            try
            {
                int namThongKe = 2025;
                DateTime ngayBatDau = new DateTime(namThongKe, 1, 1);
                DateTime ngayKetThuc = new DateTime(namThongKe, 12, 31);
                int topN = 5;

                // Gọi Stored Procedure & Function từ DB
                var thongKeDoanhThu = db.sp_ThongKeDoanhThuThang(namThongKe).ToList();

                ViewBag.TongDoanhThu = thongKeDoanhThu.Sum(t => t.DOANH_THU) ?? 0M;
                ViewBag.TongSoThang = thongKeDoanhThu.Count;

                ViewBag.TongDonHang = db.DonHang
                    .Count(dh => (dh.TrangThaiDonHang == 1 || dh.TrangThaiDonHang == 2 || dh.TrangThaiDonHang == 3)
                                  && dh.TrangThaiThanhToan == true);

                ViewBag.ThongKeDoanhThu = thongKeDoanhThu;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ThongBaoLoi"] = "Lỗi dữ liệu: " + ex.Message;
                return View();
            }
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