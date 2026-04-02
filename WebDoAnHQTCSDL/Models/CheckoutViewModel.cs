using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebDoAnHQTCSDL.Models
{
    public class CheckoutViewModel
    {
        // 1. Thông tin giỏ hàng (sử dụng lại ChiTietGioHang đã tạo)
    public List<ChiTietGioHang> CartItems { get; set; }
    public decimal TongTienHang { get; set; }
    public decimal PhiVanChuyen { get; set; } // Giả định phí cố định
    public decimal TongThanhToan
    {
        get { return TongTienHang + PhiVanChuyen; }
    }

    // 2. Thông tin khách hàng và giao hàng
    public int MaKH { get; set; } // Nếu đã đăng nhập
    
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [Display(Name = "Họ tên người nhận")]
    public string HoTenNguoiNhan { get; set; } // Dùng để nhận TÊN từ form
    
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Display(Name = "Điện thoại")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "SĐT không hợp lệ")]
    public string DienThoai { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string DiaChiGiao { get; set; }

    [Display(Name = "Ghi chú")]
    public string GhiChu { get; set; }

    // 3. Phương thức thanh toán (Dùng cho Form POST)
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    [Display(Name = "Phương thức thanh toán")]
    public string PhuongThucThanhToan { get; set; } 
    // "Tiền mặt" hoặc "Chuyển khoản"
    }
}