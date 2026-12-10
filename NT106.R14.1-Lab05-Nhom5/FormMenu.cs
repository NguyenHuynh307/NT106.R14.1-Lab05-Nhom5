namespace NT106_Lab05_Menu;

public partial class FormMenu : Form
{
    public FormMenu()
    {
        InitializeComponent();
    }

    private void btnBai01_Click(object? sender, EventArgs e) => new Lab05_Bai01.FormTrangChinh().Show();
    private void btnBai02_Click(object? sender, EventArgs e) => new Lab05_Bai02.FormMain().Show();
    private void btnBai03_Click(object? sender, EventArgs e) => new Lab05_Bai03.FormMain().Show();
    private void btnBai04_Click(object? sender, EventArgs e) => new Lab05_Bai04.FormMain().Show();
    private void btnBai05_Click(object? sender, EventArgs e) => new Lab05_Bai05.FormDangKy().Show();
    private void btnBai06_Click(object? sender, EventArgs e) => new Lab05_Bai06.FormMain().Show();
}
