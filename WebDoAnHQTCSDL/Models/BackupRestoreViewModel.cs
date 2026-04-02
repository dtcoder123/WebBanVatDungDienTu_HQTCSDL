using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebDoAnHQTCSDL.Models
{
    public class BackupRestoreViewModel
    {
        [Display(Name = "Tên File Backup (không bao gồm phần mở rộng)")]
        [Required(ErrorMessage = "Vui lòng nhập tên file backup.")]
        public string BackupFileName { get; set; }

        [Display(Name = "Chọn File Backup để Phục hồi")]
        public string SelectedRestoreFile { get; set; }

        public List<string> AvailableBackupFiles { get; set; } // Danh sách file .bak
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
    }
}