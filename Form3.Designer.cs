namespace 中考倒计时2024
{
    partial class FloatingWindow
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
            DaysBeforeExam = new Label();
            StaticText2 = new Label();
            StaticText = new Label();
            CloseFloatingWindow = new Button();
            CloseWindow = new Button();
            SuspendLayout();
            // 
            // DaysBeforeExam
            // 
            DaysBeforeExam.Anchor = AnchorStyles.Top;
            DaysBeforeExam.AutoSize = true;
            DaysBeforeExam.BackColor = Color.Transparent;
            DaysBeforeExam.Font = new Font("微软雅黑", 48F, FontStyle.Bold, GraphicsUnit.Point, 134);
            DaysBeforeExam.ForeColor = Color.Red;
            DaysBeforeExam.Location = new Point(133, 126);
            DaysBeforeExam.Name = "DaysBeforeExam";
            DaysBeforeExam.Size = new Size(157, 86);
            DaysBeforeExam.TabIndex = 4;
            DaysBeforeExam.Text = "null";
            // 
            // StaticText2
            // 
            StaticText2.Anchor = AnchorStyles.Top;
            StaticText2.AutoSize = true;
            StaticText2.BackColor = Color.Transparent;
            StaticText2.Font = new Font("宋体", 36F, FontStyle.Bold);
            StaticText2.Location = new Point(327, 153);
            StaticText2.Name = "StaticText2";
            StaticText2.Size = new Size(69, 48);
            StaticText2.TabIndex = 5;
            StaticText2.Text = "天";
            // 
            // StaticText
            // 
            StaticText.Anchor = AnchorStyles.Top;
            StaticText.AutoSize = true;
            StaticText.BackColor = Color.Transparent;
            StaticText.Font = new Font("宋体", 36F, FontStyle.Bold);
            StaticText.Location = new Point(82, 76);
            StaticText.Name = "StaticText";
            StaticText.Size = new Size(314, 48);
            StaticText.TabIndex = 3;
            StaticText.Text = "距离中考还有";
            StaticText.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CloseFloatingWindow
            // 
            CloseFloatingWindow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CloseFloatingWindow.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            CloseFloatingWindow.Location = new Point(400, 215);
            CloseFloatingWindow.Name = "CloseFloatingWindow";
            CloseFloatingWindow.Size = new Size(68, 28);
            CloseFloatingWindow.TabIndex = 10;
            CloseFloatingWindow.Text = "全屏";
            CloseFloatingWindow.Click += CloseFloatingWindow_Click;
            // 
            // CloseWindow
            // 
            CloseWindow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CloseWindow.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            CloseWindow.Location = new Point(400, 249);
            CloseWindow.Name = "CloseWindow";
            CloseWindow.Size = new Size(68, 30);
            CloseWindow.TabIndex = 9;
            CloseWindow.Text = "关闭";
            CloseWindow.Click += CloseWindow_Click;
            // 
            // FloatingWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(480, 291);
            ControlBox = false;
            Controls.Add(CloseFloatingWindow);
            Controls.Add(CloseWindow);
            Controls.Add(DaysBeforeExam);
            Controls.Add(StaticText2);
            Controls.Add(StaticText);
            FormBorderStyle = FormBorderStyle.None;
            ImeMode = ImeMode.Off;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FloatingWindow";
            ShowIcon = false;
            StartPosition = FormStartPosition.Manual;
            Text = "悬浮窗";
            TopMost = true;
            Load += FloatingWindow_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label DaysBeforeExam;
        private Label StaticText2;
        private Label StaticText;
        private Button CloseFloatingWindow;
        private Button CloseWindow;
    }
}