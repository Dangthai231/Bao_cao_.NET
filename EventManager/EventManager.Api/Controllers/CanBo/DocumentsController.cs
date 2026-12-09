using EventManager.Api.Common;
using EventManager.Api.DTOs;
using EventManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Api.Controllers.CanBo
{
    /// <summary>API "Quản lý tài liệu" của Cán bộ. Nghiệp vụ nằm trong DocumentService.</summary>
    [Route("api/canbo/documents")]
    [ApiController]
    [Authorize(Roles = Roles.CanBoOrAdmin)]
    public class DocumentsController : ControllerBase
    {
        private readonly DocumentService _documents;

        public DocumentsController(DocumentService documents)
        {
            _documents = documents;
        }

        // GET: api/canbo/documents
        [HttpGet]
        public async Task<IActionResult> GetDocuments()
            => Ok(await _documents.GetDocumentsAsync(User.ToCurrentUser()));

        // GET: api/canbo/documents/events - Sự kiện để gắn tài liệu
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents()
            => Ok(await _documents.GetEventOptionsAsync(User.ToCurrentUser()));

        // POST: api/canbo/documents - Tải lên (nội dung file dạng Base64)
        [HttpPost]
        public async Task<IActionResult> UploadDocument([FromBody] DocumentDto request)
        {
            await _documents.UploadAsync(User.ToCurrentUser(), request);
            return Ok(new { message = "Tải lên tài liệu thành công!" });
        }

        // GET: api/canbo/documents/5/download
        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadDocument(int id)
        {
            var doc = await _documents.GetForDownloadAsync(User.ToCurrentUser(), id);
            return File(doc.FileData!, doc.ContentType ?? "application/octet-stream", doc.FileName);
        }

        // DELETE: api/canbo/documents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            string fileName = await _documents.DeleteAsync(User.ToCurrentUser(), id);
            return Ok(new { message = $"Đã xóa thành công tài liệu: {fileName}" });
        }
    }
}
