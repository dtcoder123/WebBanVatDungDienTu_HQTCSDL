using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnHQTCSDL.Models
{
    [NotMapped]
    public class TonKhoChiNhanh
    {
        public int MaCN { get; set; }
        public int MaSanPham { get; set; }

        [Display(Name = "Tồn Kho Khả Dụng")]
        public int SoLuongTon { get; set; }

        [Display(Name = "Số Lượng Đặt")]
        public int SoLuongDat { get; set; }

        public virtual ChiNhanh ChiNhanh { get; set; }
        public virtual SanPham SanPham { get; set; }
    }
}