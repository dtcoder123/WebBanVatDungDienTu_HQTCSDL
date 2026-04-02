using System;
using System.Linq;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;
using WebDoAnHQTCSDL.Identity;
using System.Web.Helpers;
using System.Data.SqlClient;

namespace WebDoAnHQTCSDL.Controllers
{
    public class AccountController : Controller
    {
        private DBEntities db = new DBEntities();

        [HttpGet]
        [Route("Account/Login")]
        public ActionResult Login()
        {
            if (Session["UserID"] != null || Session["AdminID"] != null) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [Route("Account/Login")]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            // =========================================================================
            // BỔ SUNG: XỬ LÝ TÀI KHOẢN ADMIN
            // =========================================================================
            if (Email == "admin" && Password == "123456")
            {
                Session["AdminID"] = 999; // ID giả
                Session["AdminName"] = "Quản Trị Viên";
                Session["RoleID"] = 1;

                // CHUYỂN HƯỚNG ĐẾN TRANG ADMIN
                return RedirectToAction("TrangChu", "Admin");
            }
            if (Email == "staff" && Password == "123456")
            {
                Session["AdminID"] = 999; // ID giả
                Session["AdminName"] = "Nhân Viên 1";
                Session["RoleID"] = 2;

                // CHUYỂN HƯỚNG ĐẾN TRANG ADMIN
                return RedirectToAction("TrangChu", "NhanVien");
            }
            try
            {
                // 1. XÁC THỰC KHÁCH HÀNG (GIỮ NGUYÊN)
                var resultKH = db.Database.SqlQuery<SpResult>(
                    "EXEC sp_KhachHangDangNhap @TaiKhoan, @MatKhau",
                    new SqlParameter("@TaiKhoan", Email),
                    new SqlParameter("@MatKhau", Password)
                ).FirstOrDefault();

                if (resultKH != null && resultKH.KetQua == 1)
                {
                    Session["UserID"] = resultKH.MaKH;
                    Session["UserName"] = resultKH.HoTen;
                    return RedirectToAction("Index", "Home");
                }

                // 2. XÁC THỰC NHÂN VIÊN
                var resultNV = db.Database.SqlQuery<SpResult>(
                    "EXEC sp_NhanVienDangNhap @TaiKhoan, @MatKhau",
                    new SqlParameter("@TaiKhoan", Email),
                    new SqlParameter("@MatKhau", Password)
                ).FirstOrDefault();

                if (resultNV != null && resultNV.KetQua == 1)
                {
                    Session["AdminID"] = resultNV.MaNV;
                    Session["AdminName"] = resultNV.HoTen;
                    Session["RoleID"] = resultNV.MaChucVu;
                    return RedirectToAction("TrangChu", "NhanVien");

                }

                // 3. XỬ LÝ LỖI
                if (resultKH != null && resultKH.KetQua == 0)
                    ViewBag.Error = resultKH.ThongBao;
                else
                    ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác";
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
            }

            return View();
        }


        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        [Route("Account/Sign-in")]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [Route("Account/Sign-in")]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = db.Database.SqlQuery<SpResult>(
                        "EXEC sp_KhachHangDangKy @TaiKhoan, @MatKhau, @HoTen, @Email, @DienThoai, @DiaChi, @GioiTinh, @NgaySinh",
                        new SqlParameter("@TaiKhoan", model.UserName),
                        new SqlParameter("@MatKhau", model.Password),
                        new SqlParameter("@HoTen", model.HoTen),
                        new SqlParameter("@Email", model.Email),
                        new SqlParameter("@DienThoai", model.DienThoai),
                        new SqlParameter("@DiaChi", (object)model.DiaChi ?? DBNull.Value),
                        new SqlParameter("@GioiTinh", (object)model.GioiTinh ?? DBNull.Value),
                        new SqlParameter("@NgaySinh", (object)model.NgaySinh ?? DBNull.Value)
                    ).FirstOrDefault();

                    if (result != null && result.KetQua == 1)
                    {
                        ViewBag.Success = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
                        ModelState.Clear();
                        return View();
                    }
                    else
                    {
                        ViewBag.Error = result != null ? result.ThongBao : "Đăng ký thất bại";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
                }
            }
            return View(model);
        }
    }
}