using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebDoAnHQTCSDL.Models
{
    public class SpResult
    {
        public int KetQua { get; set; }
        public string ThongBao { get; set; }
        
        // Dành cho Khách Hàng
        public int? MaKH { get; set; }
        
        // Dành cho Nhân Viên
        public int? MaNV { get; set; }
        public int? MaChucVu { get; set; }
        
        // Chung
        public string HoTen { get; set; }
    }
}