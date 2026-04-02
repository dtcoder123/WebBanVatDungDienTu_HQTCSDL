using System;

using System.Collections.Generic;

using System.Configuration;

using System.Data;

using System.Data.Entity;

using System.Data.Entity.Core.EntityClient;

using System.Data.SqlClient;

using System.IO;

using System.Linq;

using System.Web;

using System.Web.Mvc;

using WebDoAnHQTCSDL.Models;



namespace WebDoAnHQTCSDL.Controllers
{

    public class ProductController : Controller
    {

        private DBEntities db = new DBEntities();



        private readonly string connectionString;



        public ProductController()
        {



            try
            {

                string fullEFConnectionString = ConfigurationManager.ConnectionStrings["DBEntities"].ConnectionString;

                EntityConnectionStringBuilder builder = new EntityConnectionStringBuilder(fullEFConnectionString);

                connectionString = builder.ProviderConnectionString;

            }

            catch (Exception)
            {

                // Nếu không thành công, dùng chuỗi đầy đủ (có thể gây lỗi ADO.NET)

                connectionString = ConfigurationManager.ConnectionStrings["DBEntities"].ConnectionString;

            }

        }



        //

        // GET: /Product/Index (Đã được cập nhật để sử dụng SP và có đầy đủ tham số)

        // Tôi giữ lại logic LINQ cũ mà bạn cung cấp để tránh xung đột không cần thiết 

        // nếu bạn chưa triển khai SP_TimKiemSanPham đầy đủ.

        [Route("SanPham")]

        [Route("SanPham/Index")]

        public ActionResult Index(string sortOrder, string keyword)
        {

            // LƯU Ý: Nếu bạn đang dùng hàm tạo ở trên, bạn không cần dòng này nữa: DBEntities db = new DBEntities();

            // Thay thế bằng db đã khai báo ở đầu class: private DBEntities db = new DBEntities();



            // Các tùy chọn sort

            ViewBag.NameSort = sortOrder == "name_asc" ? "name_desc" : "name_asc";

            ViewBag.PriceSort = sortOrder == "price_asc" ? "price_desc" : "price_asc";

            ViewBag.CurrentKeyword = keyword; // Thêm dòng này nếu bạn muốn giữ lại từ khóa tìm kiếm



            var tatCaSanPhams = db.SanPham

                .Include("DanhMuc")

                .Include("ThuongHieu")

                .AsQueryable();

            // ==========================

            // 💛 ÁP DỤNG TÌM KIẾM (SEARCH)

            // ==========================

            if (!string.IsNullOrEmpty(keyword))
            {

                tatCaSanPhams = tatCaSanPhams.Where(s =>

                    s.TenSanPham.Contains(keyword) ||

                    s.MoTa.Contains(keyword) ||

                    s.DanhMuc.TenDanhMuc.Contains(keyword) ||

                    s.ThuongHieu.TenThuongHieu.Contains(keyword)

                );

            }

            // Áp dụng sort

            switch (sortOrder)
            {

                case "name_asc":

                    tatCaSanPhams = tatCaSanPhams.OrderBy(s => s.TenSanPham);

                    break;

                case "name_desc":

                    tatCaSanPhams = tatCaSanPhams.OrderByDescending(s => s.TenSanPham);

                    break;

                case "price_asc":

                    tatCaSanPhams = tatCaSanPhams.OrderBy(s => s.GiaBan);

                    break;

                case "price_desc":

                    tatCaSanPhams = tatCaSanPhams.OrderByDescending(s => s.GiaBan);

                    break;

                default:

                    tatCaSanPhams = tatCaSanPhams.OrderBy(s => s.MaSanPham); // sort mặc định

                    break;

            }



            return View(tatCaSanPhams.ToList());

        }



        [Route("SanPham/ChiTietSanPham/{id}")]

        public ActionResult ProductDetail(int id)
        {

            var sanPham = db.SanPham.Find(id);



            if (sanPham == null)
            {

                return HttpNotFound();

            }



            return View(sanPham);

        }



        [HttpGet]

        [Route("SanPham/Edit/{id}")]

        public ActionResult Edit(int? id)
        {

            if (id == null)
            {

                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            }



            SanPham sanPham = db.SanPham

                                 .SingleOrDefault(s => s.MaSanPham == id);



            if (sanPham == null)
            {

                return HttpNotFound();

            }



            if (sanPham.TrangThai == null)
            {

                sanPham.TrangThai = false;

            }



            ViewBag.MaDanhMuc = new SelectList(db.DanhMuc, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);

            ViewBag.MaThuongHieu = new SelectList(db.ThuongHieu, "MaThuongHieu", "TenThuongHieu", sanPham.MaThuongHieu);



            return View(sanPham);

        }



        // POST: SanPham/Edit/ID

        [HttpPost]

        [ValidateAntiForgeryToken]

        [Route("SanPham/Edit/{id}")]

        public ActionResult Edit(SanPham sanPham, HttpPostedFileBase HinhAnhFile)
        {

            // Bỏ qua kiểm tra model state cho HinhAnh vì nó có thể được thay đổi bằng logic sau

            ModelState.Remove("HinhAnh");



            if (ModelState.IsValid)
            {

                // === 1. XỬ LÝ UPLOAD HÌNH ẢNH MỚI ===

                string newHinhAnhPath = sanPham.HinhAnh; // Giữ lại đường dẫn cũ



                if (HinhAnhFile != null && HinhAnhFile.ContentLength > 0)
                {

                    try
                    {

                        string extension = Path.GetExtension(HinhAnhFile.FileName);

                        string fileName = Guid.NewGuid().ToString() + extension;

                        string uploadPath = Server.MapPath("~/Content/Images/Products/");



                        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);



                        string path = Path.Combine(uploadPath, fileName);

                        HinhAnhFile.SaveAs(path);



                        // Cập nhật đường dẫn ảnh mới

                        newHinhAnhPath = "/Content/Images/Products/" + fileName;



                        // Tùy chọn: Xóa ảnh cũ (Đảm bảo đường dẫn là tuyệt đối)

                        // if (!string.IsNullOrEmpty(sanPham.HinhAnh))

                        // {

                        //     string oldPath = Server.MapPath(sanPham.HinhAnh);

                        //     if (System.IO.File.Exists(oldPath)) { System.IO.File.Delete(oldPath); }

                        // }

                    }

                    catch (Exception ex)
                    {

                        ModelState.AddModelError("", "Lỗi khi upload ảnh: " + ex.Message);

                        ViewBag.MaDanhMuc = new SelectList(db.DanhMuc, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);

                        ViewBag.MaThuongHieu = new SelectList(db.ThuongHieu, "MaThuongHieu", "TenThuongHieu", sanPham.MaThuongHieu);

                        return View(sanPham);

                    }

                }



                sanPham.HinhAnh = newHinhAnhPath; // Gán lại đường dẫn ảnh (mới hoặc cũ)



                // === 2. LƯU THAY ĐỔI VÀO DATABASE (PHƯƠNG PHÁP KHẮC PHỤC LỖI KHÔNG LƯU) ===

                try
                {

                    // 2.1. Tìm bản ghi gốc trong database (EF bắt đầu theo dõi)

                    var originalSanPham = db.SanPham.Find(sanPham.MaSanPham);



                    if (originalSanPham == null)
                    {

                        ModelState.AddModelError("", "Không tìm thấy sản phẩm cần cập nhật.");

                        throw new Exception("Entity not found.");

                    }



                    // 2.2. Cập nhật tất cả các trường từ form vào bản ghi đang được theo dõi

                    // Phương pháp này đảm bảo EF nhận diện được sự thay đổi và lưu vào DB.

                    db.Entry(originalSanPham).CurrentValues.SetValues(sanPham);



                    db.SaveChanges(); // LƯU VÀO DATABASE THÀNH CÔNG



                    // **THÔNG BÁO THÀNH CÔNG**

                    TempData["Success"] = "Cập nhật sản phẩm '{sanPham.TenSanPham}' thành công!";



                    // **CHUYỂN HƯỚNG**

                    return RedirectToAction("QuanLyKho", "Admin");

                }

                catch (Exception ex)
                {

                    ModelState.AddModelError("", "Lỗi khi cập nhật dữ liệu: " + ex.Message);

                }

            }



            // Nếu model state không hợp lệ hoặc lỗi xảy ra, tải lại DropdownList

            ViewBag.MaDanhMuc = new SelectList(db.DanhMuc, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);

            ViewBag.MaThuongHieu = new SelectList(db.ThuongHieu, "MaThuongHieu", "TenThuongHieu", sanPham.MaThuongHieu);

            return View(sanPham);

        }



        // Đảm bảo Dispose (giải phóng tài nguyên DB)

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