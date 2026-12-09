using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace EventManager.Api.Errors
{
    /// <summary>
    /// Bắt mọi lỗi chưa được xử lý trong controller, trả về JSON { message } dễ hiểu
    /// thay vì trang lỗi 500 chứa chi tiết kỹ thuật (tên bảng, câu SQL...).
    ///   - AppException            → mã HTTP của lỗi + câu thông báo của lỗi
    ///   - Lỗi MySQL khóa ngoại/trùng → 409 Conflict
    ///   - Lỗi khác                → 500, ghi log đầy đủ để lập trình viên tra cứu
    /// </summary>
    public class ApiExceptionFilter : IExceptionFilter
    {
        // Mã lỗi của MySQL
        private const int DuplicateKey = 1062;      // trùng khóa duy nhất (VD: trùng mã, trùng email)
        private const int RowIsReferenced = 1451;   // xóa dòng đang được bảng khác tham chiếu
        private const int NoReferencedRow = 1452;   // tham chiếu tới dòng không tồn tại

        private readonly ILogger<ApiExceptionFilter> _logger;

        public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var (status, message) = context.Exception switch
            {
                AppException app => (app.StatusCode, app.Message),
                DbUpdateException { InnerException: MySqlException { Number: DuplicateKey } }
                    => (409, "Dữ liệu bị trùng với bản ghi đã có, vui lòng kiểm tra lại."),
                DbUpdateException { InnerException: MySqlException { Number: RowIsReferenced or NoReferencedRow } }
                    => (409, "Dữ liệu đang được dùng ở nơi khác hoặc tham chiếu tới dữ liệu không tồn tại."),
                _ => (500, "Máy chủ gặp lỗi khi xử lý yêu cầu, vui lòng thử lại sau.")
            };

            // Lỗi không lường trước thì ghi log chi tiết (chỉ ở máy chủ, không gửi cho người dùng)
            if (status == 500)
                _logger.LogError(context.Exception, "Lỗi chưa xử lý tại {Path}", context.HttpContext.Request.Path);

            context.Result = new ObjectResult(new { message }) { StatusCode = status };
            context.ExceptionHandled = true;
        }
    }
}
