using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebDoAnHQTCSDL.Models;

namespace WebDoAnHQTCSDL.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home
        public ActionResult Index()
        {
            DBEntities db = new DBEntities();
            List<SanPham> sanPhamList = db.SanPham.ToList();
            ViewBag.DanhMucList = db.DanhMuc.ToList();
            return View(sanPhamList);
        }
        DBEntities db = new DBEntities();


        [HttpGet]
        [Route("Home/DanhMuc/{id}")]
        public ActionResult DanhMuc(int id, string sortOrder)
        {
            DBEntities db = new DBEntities();
            var sanPhamTheoDanhMuc = db.SanPham
                                        .Where(sp => sp.MaDanhMuc == id && sp.TrangThai == true)
                                        .AsQueryable();
            switch (sortOrder)
            {
                case "name_asc":
                    sanPhamTheoDanhMuc = sanPhamTheoDanhMuc.OrderBy(sp => sp.TenSanPham);
                    break;
                case "name_desc":
                    sanPhamTheoDanhMuc = sanPhamTheoDanhMuc.OrderByDescending(sp => sp.TenSanPham);
                    break;
                case "price_asc":
                    sanPhamTheoDanhMuc = sanPhamTheoDanhMuc.OrderBy(sp => sp.GiaBan);
                    break;
                case "price_desc":
                    sanPhamTheoDanhMuc = sanPhamTheoDanhMuc.OrderByDescending(sp => sp.GiaBan);
                    break;
                default:
                    sanPhamTheoDanhMuc = sanPhamTheoDanhMuc.OrderByDescending(sp => sp.NgayCapNhat); 
                    break;
            }

            // Lấy tên danh mục
            var danhMuc = db.DanhMuc.Find(id);
            ViewBag.TenDanhMuc = danhMuc != null ? danhMuc.TenDanhMuc : "Danh mục";

            // Bắt buộc ToList() để view nhận List
            var model = sanPhamTheoDanhMuc.ToList();

            // Kiểm tra dữ liệu
            if (!model.Any())
            {
                ViewBag.Message = "Danh mục này hiện chưa có sản phẩm.";
            }
            return View("~/Views/Product/Index.cshtml", model);
        }

        [HttpGet]
        [Route("Home/TaoSanPham")]
        // ===================== HIỂN THỊ FORM =======================
        public ActionResult TaoSanPham()
        {
            ViewBag.Categories = db.DanhMuc.ToList();
            ViewBag.Brands = db.ThuongHieu.ToList();

            return View();
        }

        // ===================== NHẬN FORM SUBMIT =====================
        [HttpPost]
        [Route("Home/TaoSanPham")]
        public ActionResult TaoSanPham(SanPham sp)
        {
            // ---- Checkbox xử lý thủ công ----
            sp.TrangThai = Request["TrangThai"] != null;
            sp.SanPhamMoi = Request["SanPhamMoi"] != null;
            sp.KhuyenMai = Request["KhuyenMai"] != null;
            sp.NgayCapNhat = DateTime.Now;
            db.SanPham.Add(sp);
            db.SaveChanges();
            TempData["SuccessMessage"] = "✨ Thêm sản phẩm thành công! ✨";

            return RedirectToAction("Index", "Home");
        }

        // Hiển thị danh sách sản phẩm để xóa
        [HttpGet]
        [Route("Home/XoaSanPham")]
        public ActionResult XoaSanPham()
        {
            var sanPhamList = db.SanPham.ToList();
            return View(sanPhamList);
        }

        // Thực hiện xóa sản phẩm (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaSanPham(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp != null)
            {
                db.SanPham.Remove(sp);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại!";
            }
            return RedirectToAction("XoaSanPham");
        }
	}
}