
using System.Drawing;
using System.Windows.Forms;

namespace Lab05_Bai02;

public partial class FormMain
{
    private void InitializeComponent()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 680);
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 02 - Đọc Mail IMAP";

        ResumeLayout(false);
    }
}
