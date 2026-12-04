using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Data
{
    /// <summary>
    /// Khóa theo tên của MySQL (GET_LOCK) để các thao tác "đọc mã lớn nhất rồi sinh mã mới"
    /// chạy lần lượt, tránh hai người tạo cùng lúc nhận trùng mã (CVxxx, TBxxx).
    /// </summary>
    /// <summary>Hệ thống đang bận (chờ khóa quá 15 giây) — controller trả 503 để người dùng thử lại.</summary>
    public class DbLockTimeoutException : Exception
    {
        public DbLockTimeoutException() : base("Hệ thống đang bận xử lý yêu cầu khác, vui lòng thử lại sau ít giây.") { }
    }

    internal static class DbLocks
    {
        internal static async Task<T> RunAsync<T>(AppDbContext context, string name, Func<Task<T>> action)
        {
            await context.Database.OpenConnectionAsync();
            try
            {
                // GET_LOCK trả 1 = lấy được khóa, 0 = hết thời gian chờ, NULL = lỗi
                int? acquired = await context.Database
                    .SqlQueryRaw<int?>("SELECT GET_LOCK({0}, 15) AS `Value`", name)
                    .SingleAsync();
                if (acquired != 1)
                    throw new DbLockTimeoutException();
                try
                {
                    return await action();
                }
                finally
                {
                    await context.Database.SqlQueryRaw<int?>("SELECT RELEASE_LOCK({0}) AS `Value`", name).SingleAsync();
                }
            }
            finally
            {
                await context.Database.CloseConnectionAsync();
            }
        }
    }

    /// <summary>Đổi DbLockTimeoutException thành 503 kèm thông báo, thay vì lỗi 500 chung</summary>
    public class DbLockExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not DbLockTimeoutException ex) return;
            context.Result = new ObjectResult(new { message = ex.Message }) { StatusCode = 503 };
            context.ExceptionHandled = true;
        }
    }
}
