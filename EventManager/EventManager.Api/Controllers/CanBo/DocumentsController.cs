using EventManager.Api.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EventManager.Api.Controllers.CanBo
{
    [Route("api/canbo/documents")]
    [Authorize(Roles = AuthHelper.CanBo + "," + AuthHelper.Admin)]
    [ApiController]

    public class DocumentsController :ControllerBase
    {
        private readonly AppDbContext _context;

        // Tiêm (Inject) AppDbContext vào Controller để thao tác với DB
        public DocumentsController(AppDbContext context)
        {
            _context = context;
        }

        // --- 1. API LẤY DANH SÁCH TÀI LIỆU TỪ DB ---
        [HttpGet]
        [Permission("Quản lý tài liệu sự kiện")]
        public async Task<IActionResult> GetDocuments()
        {
            // Dùng Entity Framework để lấy tất cả dữ liệu từ bảng Documents trong Database
            // Không tải cột FileData (nội dung file) khi chỉ hiển thị danh sách
            var documents = await AccessibleDocuments().AsNoTracking()
                .Select(d => new { d.Id, d.EventId, d.FileName, d.FileType, d.FileSize, d.UploadDate, d.UploadedBy, HasFile = d.FileData != null })
                .ToListAsync();
            var eventIds = documents.Select(d => d.EventId).Where(id => id > 0).Distinct().ToList();
            var titles = await _context.Events.AsNoTracking().Where(e => eventIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.Title);

            // Chuyển đổi dữ liệu từ Model (chứa cấu trúc DB) sang DTO (để gửi về WinForms hiển thị)
            var listDocs = documents.Select(doc => new DocumentDto
            {
                Id = doc.Id,
                EventId = doc.EventId,
                EventTitle = doc.EventId > 0 ? titles.GetValueOrDefault(doc.EventId, "(sự kiện đã xóa)") : "Tài liệu chung",
                FileName = doc.FileName,
                FileType = doc.FileType,
                FileSize = doc.FileSize,
                UploadDate = doc.UploadDate.ToString("dd/MM/yyyy"), // Format ngày cho đẹp
                UploadedBy = doc.UploadedBy,
                HasFile = doc.HasFile
            }).ToList();

            return Ok(listDocs);
        }

        // --- 2. API XÓA TÀI LIỆU THỰC TẾ TRONG DB ---
        [HttpDelete("{id}")]
        [Permission("Quản lý tài liệu sự kiện")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            // Tìm tài liệu trong Database theo ID
            var doc = await AccessibleDocuments().FirstOrDefaultAsync(d => d.Id == id);

            // Nếu không tìm thấy
            if (doc == null)
            {
                return NotFound(new { message = "Không tìm thấy tài liệu để xóa!" });
            }

            // Chỉ người tải lên hoặc Admin được xóa tài liệu
            if (!User.IsInRole(AuthHelper.Admin) &&
                !string.Equals(doc.UploadedBy, CurrentUsername(), StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, new { message = "Bạn chỉ được xóa tài liệu do chính mình tải lên!" });
            }

            // Xóa dòng dữ liệu đó khỏi Database
            _context.Documents.Remove(doc);

            // Lưu lại thay đổi
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã xóa thành công tài liệu: {doc.FileName}" });
        }
        /// <summary>
        /// Tài liệu được xem / tải: tài liệu chung (EventId = 0), tài liệu của sự kiện mình phụ trách,
        /// hoặc do chính mình tải lên. Admin xem tất cả.
        /// </summary>
        private IQueryable<Document> AccessibleDocuments()
        {
            if (User.IsInRole(AuthHelper.Admin)) return _context.Documents;
            var events = AuthHelper.ManagedEvents(_context, User);
            string me = CurrentUsername();
            return _context.Documents.Where(d => d.EventId == 0 || d.UploadedBy == me || events.Any(e => e.Id == d.EventId));
        }

        // GET: api/canbo/documents/events - sự kiện được chọn khi tải tài liệu lên
        [Permission("Quản lý tài liệu sự kiện")]
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents()
        {
            var events = await AuthHelper.ManagedEvents(_context, User).AsNoTracking()
                .Where(e => e.Status != "Cancelled")
                .OrderByDescending(e => e.StartDate)
                .Select(e => new { e.Id, e.Title })
                .ToListAsync();
            return Ok(events);
        }

        private string CurrentUsername() =>
            User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
            ?? User.FindFirst("unique_name")?.Value ?? string.Empty;

        private const int MaxFileBytes = 10 * 1024 * 1024; // 10 MB

        // --- 3. API TẢI LÊN: lưu cả nội dung file vào CSDL (không cần thư mục lưu trữ riêng) ---
        [HttpPost]
        [Permission("Quản lý tài liệu sự kiện")]
        public async Task<IActionResult> UploadDocument([FromBody] DocumentDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FileName))
                return BadRequest(new { message = "Chưa chọn tài liệu!" });

            if (string.IsNullOrWhiteSpace(request.FileContentBase64))
                return BadRequest(new { message = "Chưa có nội dung file!" });

            byte[] data;
            try { data = Convert.FromBase64String(request.FileContentBase64); }
            catch (FormatException) { return BadRequest(new { message = "Nội dung file không hợp lệ!" }); }
            if (data.Length == 0)
                return BadRequest(new { message = "File không có nội dung!" });
            if (data.Length > MaxFileBytes)
                return BadRequest(new { message = "File vượt quá 10 MB!" });

            int eventId = Math.Max(0, request.EventId);
            if (eventId > 0 && !await AuthHelper.ManagedEvents(_context, User).AnyAsync(e => e.Id == eventId))
                return BadRequest(new { message = "Chỉ gắn được tài liệu vào sự kiện bạn phụ trách!" });

            var newDoc = new Document
            {
                EventId = eventId,
                FileName = System.IO.Path.GetFileName(request.FileName),
                FileType = request.FileType,
                // Kích thước tính từ nội dung thật, không tin giá trị client gửi
                FileSize = data.Length >= 1024 * 1024 ? $"{data.Length / 1024.0 / 1024.0:0.##} MB" : $"{Math.Max(1, data.Length / 1024)} KB",
                UploadDate = DateTime.Now,
                // Người tải lên lấy từ tài khoản đang đăng nhập (JWT)
                UploadedBy = string.IsNullOrEmpty(CurrentUsername()) ? "Cán bộ" : CurrentUsername(),
                FileData = data,
                ContentType = "application/octet-stream"
            };
            _context.Documents.Add(newDoc);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Tải lên tài liệu thành công!" });
        }

        // --- 4. API TẢI VỀ: trả nội dung file đã lưu ---
        [HttpGet("{id}/download")]
        [Permission("Quản lý tài liệu sự kiện")]
        public async Task<IActionResult> DownloadDocument(int id)
        {
            var doc = await AccessibleDocuments().AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
            if (doc == null) return NotFound(new { message = "Không tìm thấy tài liệu!" });
            if (doc.FileData == null || doc.FileData.Length == 0)
                return NotFound(new { message = "Tài liệu này chỉ có thông tin, chưa lưu nội dung file (tải lên từ phiên bản cũ)." });
            return File(doc.FileData, doc.ContentType ?? "application/octet-stream", doc.FileName);
        }
    }
}
