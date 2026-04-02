
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;

namespace WebDoAnHQTCSDL.Controllers
{
    public class CartController : Controller
    {
        // Giả định DBEntities là tên DbContext của bạn
        DBEntities db = new DBEntities();

        // Key dùng để lưu Giỏ hàng trong Session
        private const string CART_SESSION = "CART_SESSION";

        #region Xử Lý Giỏ Hàng

        // Lấy giỏ hàng từ Session
        public List<ChiTietGioHang> LayGioHang()
        {
            var cart = Session[CART_SESSION];
            if (cart == null)
            {
                // Nếu chưa có, tạo mới và lưu vào Session
                var newCart = new List<ChiTietGioHang>();
                Session[CART_SESSION] = newCart;
                return newCart;
            }
            return (List<ChiTietGioHang>)cart;
        }

        // Action Thêm sản phẩm vào giỏ (Dùng để test)
        // Ví dụ: /Cart/ThemVaoGio?maSP=1&soLuong=1
        public ActionResult ThemVaoGio(int maSP, int soLuong = 1)
        {
            var gioHang = LayGioHang();
            var sanPham = db.SanPham.SingleOrDefault(sp => sp.MaSanPham == maSP);

            if (sanPham == null)
            {
                // Sản phẩm không tồn tại
                return RedirectToAction("Index", "Home");
            }

            var item = gioHang.SingleOrDefault(i => i.MaSanPham == maSP);

            if (item != null)
            {
                // Nếu sản phẩm đã có trong giỏ, tăng số lượng
                item.SoLuong += soLuong;
            }
            else
            {
                // Nếu chưa có, tạo chi tiết mới và thêm vào giỏ
                var newItem = new ChiTietGioHang
                {
                    MaSanPham = sanPham.MaSanPham,
                    TenSanPham = sanPham.TenSanPham,
                    HinhAnh = sanPham.HinhAnh,
                    GiaBan = sanPham.GiaBan.Value, // Giả định GiaBan luôn có giá trị
                    SoLuong = soLuong
                };
                gioHang.Add(newItem);
            }

            // Lưu lại giỏ hàng vào Session
            Session[CART_SESSION] = gioHang;

            // Chuyển hướng đến trang Giỏ hàng
            return RedirectToAction("Cart_GUI");
        }

        #endregion

        // GET: /Cart/Cart_GUI
        [Route("Cart/Index")]
        public ActionResult Cart_GUI()
        {
            var gioHang = LayGioHang();

            // Tính tổng tiền cho View
            decimal tongTien = gioHang.Sum(item => item.ThanhTien);
            ViewBag.TongTien = tongTien;

            // Trả về View với danh sách chi tiết giỏ hàng
            return View(gioHang);
        }

        // Cập nhật số lượng sản phẩm
        public ActionResult CapNhatSoLuong(int maSP, int soLuongMoi)
        {
            var gioHang = LayGioHang();
            var item = gioHang.SingleOrDefault(i => i.MaSanPham == maSP);

            if (item != null && soLuongMoi > 0)
            {
                item.SoLuong = soLuongMoi;
                Session[CART_SESSION] = gioHang;
            }
            return RedirectToAction("Cart_GUI");
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public ActionResult XoaSanPham(int maSP)
        {
            var gioHang = LayGioHang();
            var item = gioHang.SingleOrDefault(i => i.MaSanPham == maSP);

            if (item != null)
            {
                gioHang.Remove(item);
                Session[CART_SESSION] = gioHang;
            }
            return RedirectToAction("Cart_GUI");
        }
    }
}