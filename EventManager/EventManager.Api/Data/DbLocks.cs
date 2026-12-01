using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Api.Data
{
    /// <summary>
    /// Khóa theo tên của MySQL (GET_LOCK) để các thao tác "đọc mã lớn nhất rồi sinh mã mới"
    /// chạy lần lượt, tránh hai người tạo cùng lúc nhận trùng mã (CVxxx, TBxxx).
    /// </summary>
    internal static class DbLocks
    {
        internal static async Task<T> RunAsync<T>(AppDbContext context, string name, Func<Task<T>> action)
        {
            await context.Database.OpenConnectionAsync();
            try
            {
                await context.Database.ExecuteSqlRawAsync("SELECT GET_LOCK({0}, 15)", name);
                try
                {
                    return await action();
                }
                finally
                {
                    await context.Database.ExecuteSqlRawAsync("SELECT RELEASE_LOCK({0})", name);
                }
            }
            finally
            {
                await context.Database.CloseConnectionAsync();
            }
        }
    }
}
