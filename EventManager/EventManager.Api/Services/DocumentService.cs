using EventManager.Api.Common;
using EventManager.Api.Data;
using EventManager.Api.DTOs;
using EventManager.Api.Errors;
using EventManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Services
{
    /// <summary>
    /// Nghiệp vụ "Quản lý tài liệu" của Cán bộ. Nội dung file lưu thẳng trong CSDL (cột FileData).
    /// Cán bộ thấy: tài liệu chung (EventId = 0), tài liệu của sự kiện mình phụ trách, tài liệu do mình tải lên.
    /// </summary>
    public class DocumentService
    {
        private const int MaxFileBytes = 10 * 1024 * 1024; // 10 MB

        private readonly AppDbContext _context;

        public DocumentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DocumentDto>> GetDocumentsAsync(CurrentUser user)
        {
            // Không tải cột FileData (nội dung file) khi chỉ hiển thị danh sách
            var documents = await VisibleDocuments(user).AsNoTracking()
                .Select(d => new { d.Id, d.EventId, d.FileName, d.FileType, d.FileSize, d.UploadDate, d.UploadedBy, HasFile = d.FileData != null })
                .ToListAsync();
            var eventIds = documents.Select(d => d.EventId).Where(id => id > 0).Distinct().ToList();
            var eventTitles = await _context.Events.AsNoTracking()
                .Where(e => eventIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.Title);

            return documents.Select(d => new DocumentDto
            {
                Id = d.Id,
                EventId = d.EventId,
                EventTitle = d.EventId > 0 ? eventTitles.GetValueOrDefault(d.EventId, "(sự kiện đã xóa)") : "Tài liệu chung",
                FileName = d.FileName,
                FileType = d.FileType,
                FileSize = d.FileSize,
                UploadDate = d.UploadDate.ToString("dd/MM/yyyy"),
                UploadedBy = d.UploadedBy,
                HasFile = d.HasFile
            }).ToList();
        }

        /// <summary>Sự kiện (chưa hủy) cán bộ được gắn tài liệu vào.</summary>
        public async Task<List<EventOptionDto>> GetEventOptionsAsync(CurrentUser user)
        {
            return await StaffScope.ManagedEvents(_context, user).AsNoTracking()
                .Where(e => e.Status != EventStatus.Cancelled)
                .OrderByDescending(e => e.StartDate)
                .Select(e => new EventOptionDto { Id = e.Id, Title = e.Title })
                .ToListAsync();
        }

        public async Task UploadAsync(CurrentUser user, DocumentDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FileName))
                throw AppException.BadRequest("Chưa chọn tài liệu!");
            byte[] data = ReadFileContent(request.FileContentBase64);

            int eventId = Math.Max(0, request.EventId);
            if (eventId > 0 && !await StaffScope.ManagedEvents(_context, user).AnyAsync(e => e.Id == eventId))
                throw AppException.BadRequest("Chỉ gắn được tài liệu vào sự kiện bạn phụ trách!");

            _context.Documents.Add(new Document
            {
                EventId = eventId,
                FileName = Path.GetFileName(request.FileName),
                FileType = request.FileType,
                FileSize = FormatSize(data.Length), // tính từ nội dung thật, không tin giá trị client gửi
                UploadDate = DateTime.Now,
                UploadedBy = string.IsNullOrEmpty(user.Username) ? "Cán bộ" : user.Username,
                FileData = data,
                ContentType = "application/octet-stream"
            });
            await _context.SaveChangesAsync();
        }

        /// <summary>Trả về tài liệu kèm nội dung file để tải về.</summary>
        public async Task<Document> GetForDownloadAsync(CurrentUser user, int id)
        {
            var doc = await VisibleDocuments(user).AsNoTracking().FirstOrDefaultAsync(d => d.Id == id)
                      ?? throw AppException.NotFound("Không tìm thấy tài liệu!");
            if (doc.FileData == null || doc.FileData.Length == 0)
                throw AppException.NotFound("Tài liệu này chỉ có thông tin, chưa lưu nội dung file (tải lên từ phiên bản cũ).");
            return doc;
        }

        /// <summary>Chỉ người tải lên hoặc Admin được xóa. Trả về tên file đã xóa.</summary>
        public async Task<string> DeleteAsync(CurrentUser user, int id)
        {
            var doc = await VisibleDocuments(user).FirstOrDefaultAsync(d => d.Id == id)
                      ?? throw AppException.NotFound("Không tìm thấy tài liệu để xóa!");
            if (!user.IsAdmin && !string.Equals(doc.UploadedBy, user.Username, StringComparison.OrdinalIgnoreCase))
                throw AppException.Forbidden("Bạn chỉ được xóa tài liệu do chính mình tải lên!");

            _context.Documents.Remove(doc);
            await _context.SaveChangesAsync();
            return doc.FileName;
        }

        private IQueryable<Document> VisibleDocuments(CurrentUser user)
        {
            if (user.IsAdmin) return _context.Documents;
            var events = StaffScope.ManagedEvents(_context, user);
            return _context.Documents.Where(d => d.EventId == 0 || d.UploadedBy == user.Username || events.Any(e => e.Id == d.EventId));
        }

        /// <summary>Giải mã nội dung file (Base64) và kiểm tra kích thước.</summary>
        private static byte[] ReadFileContent(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                throw AppException.BadRequest("Chưa có nội dung file!");

            byte[] data;
            try { data = Convert.FromBase64String(base64); }
            catch (FormatException) { throw AppException.BadRequest("Nội dung file không hợp lệ!"); }

            if (data.Length == 0) throw AppException.BadRequest("File không có nội dung!");
            if (data.Length > MaxFileBytes) throw AppException.BadRequest("File vượt quá 10 MB!");
            return data;
        }

        private static string FormatSize(int bytes)
            => bytes >= 1024 * 1024 ? $"{bytes / 1024.0 / 1024.0:0.##} MB" : $"{Math.Max(1, bytes / 1024)} KB";
    }
}
