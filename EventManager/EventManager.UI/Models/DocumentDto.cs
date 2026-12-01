using System;
using System.Collections.Generic;
using System.Text;

namespace EventManager.UI.Models
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FileSize { get; set; } = string.Empty;
        public string UploadDate { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // Đường dẫn lưu file vật lý trên máy chủ

        /// <summary>Nội dung file (Base64) gửi kèm khi tải lên — máy chủ lưu vào CSDL.</summary>
        public string FileContentBase64 { get; set; }

        /// <summary>true nếu tài liệu có lưu nội dung file (nhấp đúp để tải về).</summary>
        public bool HasFile { get; set; }
    }
}
