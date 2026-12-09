namespace EventManager.UI.UserControls.SinhVien
{
    /// <summary>Thẻ thống kê của Sinh viên: giống Admin, chỉ khác màu chữ tiêu đề</summary>
    public sealed class SinhVienMetricLabel : MetricLabel
    {
        protected override Color TitleColor => SinhVienTheme.SubText;
    }
}
