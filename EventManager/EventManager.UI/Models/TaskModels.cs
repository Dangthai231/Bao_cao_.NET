using System;

namespace EventManager.UI.Models
{
    public class TaskItemDto
    {
        public long Id { get; set; }
        public bool CanEdit { get; set; } // false = chỉ được cập nhật tiến độ (việc được giao)
        public string MaCv { get; set; } = string.Empty;
        public string TenCongViec { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public long? SuKienId { get; set; }
        public string? TenSuKien { get; set; }
        public string? NhanSu { get; set; }
        public string MucDoUuTien { get; set; } = "Trung bình";
        public DateTime? HanChot { get; set; }
        public int TienDo { get; set; } = 0;
        public string TrangThai { get; set; } = "Chưa bắt đầu";
        public DateTime? NgayTao { get; set; }

        public string HanChotFormatted => HanChot?.ToString("yyyy-MM-dd") ?? "";
        public bool IsOverdue => TrangThai != "Hoàn thành" && HanChot.HasValue && HanChot.Value.Date < DateTime.Today;
    }

    public class CreateTaskDto
    {
        public string TenCongViec { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public long? SuKienId { get; set; }
        public string? TenSuKien { get; set; }
        public string? NhanSu { get; set; }
        public string MucDoUuTien { get; set; } = "Trung bình";
        public DateTime? HanChot { get; set; }
        public int TienDo { get; set; } = 0;
        public string TrangThai { get; set; } = "Chưa bắt đầu";
    }

    public class UpdateTaskDto
    {
        public string TenCongViec { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public long? SuKienId { get; set; }
        public string? TenSuKien { get; set; }
        public string? NhanSu { get; set; }
        public string MucDoUuTien { get; set; } = "Trung bình";
        public DateTime? HanChot { get; set; }
        public int TienDo { get; set; }
        public string TrangThai { get; set; } = "Chưa bắt đầu";
    }

    public class AssignTaskDto
    {
        public string NhanSu { get; set; } = string.Empty;
    }

    public class TaskSummaryDto
    {
        public int TongCongViec { get; set; }
        public int DangThucHien { get; set; }
        public int HoanThanh { get; set; }
        public int QuaHan { get; set; }
        public int TienDoTrungBinh { get; set; }
    }

    public class TaskEventOptionDto
    {
        public long Id { get; set; }
        public string TenSuKien { get; set; } = string.Empty;
    }

    public class TaskUserOptionDto
    {
        public string DisplayText { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
