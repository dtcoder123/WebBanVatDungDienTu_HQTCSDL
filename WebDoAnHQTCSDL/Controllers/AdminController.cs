using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;
namespace WebDoAnHQTCSDL.Controllers
{
    public class AdminController : Controller
    {
        private const int TRANG_THAI_DANG_CHO = 0;
        // Sử dụng DBEntities theo khai báo của bạn
        private DBEntities db = new DBEntities();

        // Khởi tạo connectionString ngay khi khai báo

        [Route("Admin/TrangChu")]
        public ActionResult TrangChu()
        {
            return View();
        }
        [Route("Admin/QuanLyKho")]
        public ActionResult QuanLyKho(string searchTerm, string serialImei)
        {
            int id;
            var productsQuery = db.SanPham.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                if (int.TryParse(searchTerm, out id))
                {
                    productsQuery = productsQuery.Where(p =>
                        p.TenSanPham.Contains(searchTerm) ||
                        p.MaSanPham == id
                    );
                }
                else
                {
                    productsQuery = productsQuery.Where(p => p.TenSanPham.Contains(searchTerm));
                }
                ViewBag.SearchTerm = searchTerm;
            }
            // Thực thi truy vấn một lần duy nhất
            var productList = productsQuery.ToList();

            foreach (var sanPham in productList)
            {
                sanPham.TotalStock = sanPham.SoLuongTon ?? 0;
                sanPham.TotalOrdered = 0; 
            }
            return View(productList);
        }

        public ActionResult DonHangDangCho()
        {
            var donHangDangCho = db.DonHang
                .Include(dh => dh.KhachHang) // Đảm bảo tải KhachHang (dùng để lấy tên đăng nhập nếu tồn tại)
                .Where(dh => dh.TrangThaiDonHang == TRANG_THAI_DANG_CHO)
                .OrderByDescending(dh => dh.NgayDat)
                .ToList();

            ViewBag.TrangThaiHienTai = "Đơn hàng đang chờ xử lý";

            // Trả về View với danh sách đơn hàng đang chờ
            return View(donHangDangCho);
        }

        public ActionResult ChiTietDonHang(int? maDH)
        {
            if (maDH == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Load chi tiết đơn hàng cùng với Khách hàng, Chi Tiết Đơn Hàng và Sản Phẩm
            var donHang = db.DonHang
                .Include(dh => dh.KhachHang)
                .Include(dh => dh.ChiTietDonHang.Select(ct => ct.SanPham))
                .SingleOrDefault(dh => dh.MaDonHang == maDH);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Tạo map trạng thái để View dễ hiển thị
            ViewBag.TrangThaiMap = new Dictionary<int, string>
    {
        { 0, "Đang Chờ" },
        { 1, "Đã Xác Nhận" },
        { 2, "Đang Giao Hàng" },
        { 3, "Giao Hàng Thành Công" },
        { 4, "Đã Hủy" }
    };

            // Truyền trạng thái hiện tại để hiển thị
            ViewBag.TrangThaiHienTai = ViewBag.TrangThaiMap.ContainsKey(donHang.TrangThaiDonHang ?? -1)
                                        ? ViewBag.TrangThaiMap[donHang.TrangThaiDonHang ?? -1]
                                        : "Trạng thái không xác định";

            return View(donHang);
        }

        // Action xử lý việc xác nhận đơn hàng (chuyển trạng thái)
        // Trong AdminController.cs, Action CapNhatTrangThai đã sửa

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatTrangThai(int maDH, int trangThaiMoi)
        {
            var donHang = db.DonHang
                .Include(dh => dh.ChiTietDonHang.Select(ct => ct.SanPham)) // Cần Include ChiTietDonHang và SanPham
                .SingleOrDefault(dh => dh.MaDonHang == maDH);

            if (donHang == null)
            {
                TempData["ThongBaoLoi"] = "Không tìm thấy đơn hàng cần cập nhật.";
                return RedirectToAction("DonHangDangCho");
            }

            // -------------------------------------------------------------------------
            // BỔ SUNG LOGIC KIỂM TRA VÀ TRỪ TỒN KHO KHI XÁC NHẬN (trangThaiMoi = 1)
            // -------------------------------------------------------------------------

            // Chỉ thực hiện trừ tồn kho nếu đơn hàng chuyển từ trạng thái 'Đang Chờ' (0) sang 'Đã Xác Nhận' (1)
            if (donHang.TrangThaiDonHang == TRANG_THAI_DANG_CHO && trangThaiMoi == 1)
            {
                var sanPhamBiThieu = new List<string>();

                foreach (var chiTiet in donHang.ChiTietDonHang)
                {
                    var sanPham = chiTiet.SanPham;

                    // Kiểm tra tồn kho trước khi trừ
                    if (sanPham.SoLuongTon < chiTiet.SoLuong)
                    {
                        // SỬ DỤNG STRING.FORMAT() thay vì String Interpolation
                        sanPhamBiThieu.Add(String.Format("{0} (Còn: {1})", sanPham.TenSanPham, sanPham.SoLuongTon ?? 0));
                    }
                }

                // Nếu có sản phẩm nào bị thiếu hụt:
                if (sanPhamBiThieu.Any())
                {
                    string danhSachThieu = string.Join(", ", sanPhamBiThieu);
                    // SỬ DỤNG STRING.FORMAT()
                    TempData["ThongBaoLoi"] = String.Format("LỖI: Không thể xác nhận đơn hàng. Tồn kho không đủ cho các sản phẩm: {0}", danhSachThieu);

                    // Không thay đổi trạng thái và quay lại trang chi tiết
                    return RedirectToAction("ChiTietDonHang", new { maDH = maDH });
                }

                // Nếu tồn kho đủ, thực hiện trừ tồn kho cho tất cả sản phẩm trong đơn hàng
                foreach (var chiTiet in donHang.ChiTietDonHang)
                {
                    chiTiet.SanPham.SoLuongTon -= chiTiet.SoLuong;
                    if (chiTiet.SanPham.SoLuongTon < 0)
                    {
                        chiTiet.SanPham.SoLuongTon = 0;
                    }
                }
            }

            // Logic hoàn lại tồn kho nếu hủy (trạng thái 4)
            if (donHang.TrangThaiDonHang != 4 && trangThaiMoi == 4)
            {
                foreach (var chiTiet in donHang.ChiTietDonHang)
                {
                    chiTiet.SanPham.SoLuongTon += chiTiet.SoLuong;
                }
            }
            // -------------------------------------------------------------------------

            // Cập nhật trạng thái đơn hàng
            donHang.TrangThaiDonHang = trangThaiMoi;

            db.SaveChanges();

            // SỬ DỤNG STRING.FORMAT()
            TempData["ThongBaoThanhCong"] = String.Format("Đã cập nhật trạng thái đơn hàng {0} thành công!", maDH);
            return RedirectToAction("ChiTietDonHang", new { maDH = maDH });
        }


        [Route("Admin/QuanLyTatCaDonHang")]
        public ActionResult QuanLyTatCaDonHang(int? trangThaiLoc)
        {
            var query = db.DonHang.Include(dh => dh.KhachHang).AsQueryable();
            string tieuDe = "Tất Cả Đơn Hàng";

            if (trangThaiLoc.HasValue)
            {
                // Lọc theo trạng thái cụ thể nếu được cung cấp
                query = query.Where(dh => dh.TrangThaiDonHang == trangThaiLoc.Value);
                tieuDe = "Đơn Hàng Trạng Thái " + trangThaiLoc.Value;
            }
            else
            {
                // Loại trừ trạng thái Đang Chờ nếu muốn chỉ xem đơn hàng đã xử lý
                // query = query.Where(dh => dh.TrangThaiDonHang != TRANG_THAI_DANG_CHO);
                // tieuDe = "Đơn Hàng Đã Xử Lý";
            }

            var donHangList = query.OrderByDescending(dh => dh.NgayDat).ToList();

            ViewBag.TrangThaiHienTai = tieuDe;

            // Tạo Dictionary map số trạng thái sang tên hiển thị (giúp View dễ hiển thị hơn)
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

        [Route("Admin/ThongKe")]
        public ActionResult ThongKe()
        {
            try
            {
                // Khai báo tham số cho SP và Function
                int namThongKe = 2025;
                DateTime ngayBatDau = new DateTime(namThongKe, 1, 1);
                DateTime ngayKetThuc = new DateTime(namThongKe, 12, 31);
                int topN = 5;

                // 1. Lấy Thống kê Doanh thu theo tháng (ĐÃ SỬA: Thêm tham số namThongKe)
                var thongKeDoanhThu = db.sp_ThongKeDoanhThuThang(namThongKe).ToList();

                // 2. Sản phẩm Bán chạy nhất (ĐÃ SỬA: Thêm 3 tham số bắt buộc)
                //var sanPhamBanChay = db.fn_SanPhamBanChayNhat(ngayBatDau, ngayKetThuc, topN).ToList();

                // 3. Tính tổng quan
                // TongTien trong SP là DECIMAL(18,0). Dùng 0M làm giá trị mặc định nếu Sum là null.
                ViewBag.TongDoanhThu = thongKeDoanhThu.Sum(t => t.DOANH_THU) ?? 0M;
                ViewBag.TongSoThang = thongKeDoanhThu.Count;

                // 4. Tổng đơn hàng đã tính vào doanh thu (ĐÃ SỬA LỖI CS0019)
                // Lỗi xảy ra vì bạn đặt toán tử && bên ngoài Count(). Đặt toàn bộ điều kiện vào bên trong Count().
                // Tính đơn hàng Đã Xác Nhận (1) HOẶC Hoàn tất (2) VÀ Đã Thanh Toán (1)
                ViewBag.TongDonHang = db.DonHang
                    .Count(dh => (dh.TrangThaiDonHang == 1 || dh.TrangThaiDonHang == 2) && dh.TrangThaiThanhToan == true);

                ViewBag.ThongKeDoanhThu = thongKeDoanhThu;
                //ViewBag.SanPhamBanChay = sanPhamBanChay;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ThongBaoLoi"] = "Lỗi khi lấy dữ liệu thống kê: " + ex.Message;
                return View();
            }
        }
        
        // Đảm bảo Dispose (giải phóng tài nguyên DB)

        // =========================================================================
        // CHỨC NĂNG NHẬP KHO (Xử lý qua POST từ QuanLyKho View)
        // =========================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NhapKhoTrucTiep(int maSP, int soLuongNhap)
        {
            if (soLuongNhap <= 0)
            {
                TempData["ThongBaoLoi"] = "Số lượng nhập kho phải lớn hơn 0.";
                return RedirectToAction("QuanLyKho");
            }

            var sanPham = db.SanPham.SingleOrDefault(sp => sp.MaSanPham == maSP);

            if (sanPham == null)
            {
                TempData["ThongBaoLoi"] = "Không tìm thấy sản phẩm để nhập kho.";
                return RedirectToAction("QuanLyKho");
            }

            // Cập nhật số lượng tồn
            sanPham.SoLuongTon = (sanPham.SoLuongTon ?? 0) + soLuongNhap;
            db.SaveChanges();

            // SỬ DỤNG STRING.FORMAT()
            TempData["ThongBaoThanhCong"] = String.Format("Đã nhập thành công {0} đơn vị sản phẩm {1}.", soLuongNhap, sanPham.TenSanPham);
            return RedirectToAction("QuanLyKho");
        }


        // =========================================================================
        // CHỨC NĂNG XUẤT KHO (Xử lý qua POST từ QuanLyKho View)
        // =========================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XuatKhoTrucTiep(int maSP, int soLuongXuat)
        {
            if (soLuongXuat <= 0)
            {
                TempData["ThongBaoLoi"] = "Số lượng xuất kho phải lớn hơn 0.";
                return RedirectToAction("QuanLyKho");
            }

            var sanPham = db.SanPham.SingleOrDefault(sp => sp.MaSanPham == maSP);

            if (sanPham == null)
            {
                TempData["ThongBaoLoi"] = "Không tìm thấy sản phẩm để xuất kho.";
                return RedirectToAction("QuanLyKho");
            }

            // Kiểm tra tồn kho trước khi xuất
            if (sanPham.SoLuongTon < soLuongXuat)
            {
                // SỬ DỤNG STRING.FORMAT()
                TempData["ThongBaoLoi"] = String.Format("LỖI: Tồn kho hiện tại ({0}) không đủ để xuất {1} đơn vị.", sanPham.SoLuongTon ?? 0, soLuongXuat);
                return RedirectToAction("QuanLyKho");
            }

            // Cập nhật số lượng tồn
            sanPham.SoLuongTon -= soLuongXuat;
            db.SaveChanges();

            // SỬ DỤNG STRING.FORMAT()
            TempData["ThongBaoThanhCong"] = String.Format("Đã xuất thành công {0} đơn vị sản phẩm {1} khỏi kho.", soLuongXuat, sanPham.TenSanPham);
            return RedirectToAction("QuanLyKho");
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