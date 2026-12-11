
using System.Drawing;
using System.Windows.Forms;

namespace Lab05_Bai06;

partial class FormMain
{
    private void InitializeComponent()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1250, 800);
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "FormMain";
        Text = "Lab 5 - Email Client";

        ResumeLayout(false);
    }
}
