namespace EventManager.UI.Forms
{
    /// <summary>
    /// Hộp thoại chỉ để xem: dòng tóm tắt ở trên + bảng dữ liệu bên dưới
    /// (kết quả tìm kiếm chung, danh sách tất cả sự kiện). Bố cục vẽ trong Designer.
    /// </summary>
    public partial class XemBangForm : Form
    {
        public XemBangForm()
        {
            InitializeComponent();
        }

        /// <param name="addColumns">Hàm thêm các cột cho bảng (VD: AdminGridHelper.AddEventColumns)</param>
        public XemBangForm(Form owner, string title, string summary, Size size,
            Action<DataGridView> addColumns, object data) : this()
        {
            Text = title;
            Font = owner.Font;
            ClientSize = size;
            MinimumSize = new Size(size.Width - 200, size.Height - 120);
            lblSummary.Text = summary;

            UserControls.Admin.AdminGridHelper.Setup(grid);
            addColumns(grid);
            grid.DataSource = data;
        }
    }
}
