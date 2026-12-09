namespace Lab05_Bai04;

partial class FormMain
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblPlaceholder = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblPlaceholder = new Label();
        SuspendLayout();

        lblPlaceholder.AutoSize = false;
        lblPlaceholder.Dock = DockStyle.Fill;
        lblPlaceholder.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblPlaceholder.Text = "Bài 04 - Quản lý phòng vé v5";
        lblPlaceholder.TextAlign = ContentAlignment.MiddleCenter;

        Controls.Add(lblPlaceholder);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 420);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 04 - Quản lý phòng vé v5";
        ResumeLayout(false);
    }
}
