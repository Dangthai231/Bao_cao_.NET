namespace EventManager.Api.DTOs
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FileSize { get; set; } = string.Empty;
        public string UploadDate { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = string.Empty;

        /// <summary>Chỉ dùng khi tải lên: nội dung file mã hóa Base64.</summary>
        public string? FileContentBase64 { get; set; }

        /// <summary>true nếu tài liệu có lưu nội dung file (tải về được).</summary>
        public bool HasFile { get; set; }
    }
}
