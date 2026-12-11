namespace Lab05_Bai01
{
    partial class FormTrangChinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSend = new Button();
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            txtBody = new TextBox();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(27, 32);
            btnSend.Margin = new Padding(3, 4, 3, 4);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 61);
            btnSend.TabIndex = 0;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(146, 37);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(29, 20);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "Từ:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(213, 33);
            txtFrom.Margin = new Padding(3, 4, 3, 4);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(315, 27);
            txtFrom.TabIndex = 2;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(146, 80);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(39, 20);
            lblTo.TabIndex = 3;
            lblTo.Text = "Đến:";
            // 
            // txtTo
            // 
            txtTo.Location = new Point(213, 76);
            txtTo.Margin = new Padding(3, 4, 3, 4);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(315, 27);
            txtTo.TabIndex = 4;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(123, 137);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(61, 20);
            lblSubject.TabIndex = 5;
            lblSubject.Text = "Tiêu đề:";
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(213, 133);
            txtSubject.Margin = new Padding(3, 4, 3, 4);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(665, 27);
            txtSubject.TabIndex = 6;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(123, 184);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(74, 20);
            lblBody.TabIndex = 7;
            lblBody.Text = "Nội dung:";
            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Location = new Point(213, 180);
            txtBody.Margin = new Padding(3, 4, 3, 4);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(665, 379);
            txtBody.TabIndex = 8;
            // 
            // FormTrangChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(txtBody);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            Controls.Add(btnSend);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormTrangChinh";
            Text = "Ứng dụng gửi Email";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private TextBox txtBody;
    }
}
