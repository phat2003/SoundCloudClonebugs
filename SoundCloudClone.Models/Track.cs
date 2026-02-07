using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundCloudClone.Models
{
    public class Track
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên bài hát")]
        [StringLength(100)]
        public string Title { get; set; }

        // Thay vì liên kết với User ID, ta dùng chuỗi string để lưu tên ca sĩ tạm thời
        [StringLength(50)]
        public string? ArtistName { get; set; }

        public string? Description { get; set; }

        
        
        [ValidateNever]
        public string? FileUrl { get; set; } // Quan trọng nhất: Đường dẫn file nhạc
        [ValidateNever]
        public string? CoverArtUrl { get; set; } // Đường dẫn ảnh bìa (tùy chọn)

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
