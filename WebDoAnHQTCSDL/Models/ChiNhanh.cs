using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace WebDoAnHQTCSDL.Models
{
    [NotMapped]
    public class ChiNhanh
    {
        // Khóa chính giả định
        public int MaCN { get; set; }

        [StringLength(100)]
        [Display(Name = "Tên Chi Nhánh")]
        public string TenChiNhanh { get; set; }

        [StringLength(200)]
        [Display(Name = "Địa Chỉ")]
        public string DiaChi { get; set; }

        [StringLength(20)]
        [Display(Name = "Điện Thoại")]
        public string DienThoai { get; set; }

        // Mối quan hệ: Một Chi nhánh có nhiều bản ghi tồn kho chi tiết (Giả lập)
        // [NotMapped] public virtual ICollection<TonKhoChiNhanh> TonKhoChiNhanhs { get; set; }
    }
}