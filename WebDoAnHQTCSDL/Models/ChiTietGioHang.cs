using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebDoAnHQTCSDL.Models
{
    public class ChiTietGioHang
    {
        // Lấy từ bảng SanPham
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string HinhAnh { get; set; }
        public decimal GiaBan { get; set; }

        // Thuộc tính Giỏ hàng
        public int SoLuong { get; set; }

        // Thuộc tính tính toán
        public decimal ThanhTien
        {
            get { return SoLuong * GiaBan; }
        }
    }
}