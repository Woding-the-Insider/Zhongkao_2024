namespace 中考倒计时2024
{
    partial class MainPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        Label StaticText;
        Button CloseWindow;
        private void InitializeComponent()
        {
            StaticText = new Label();
            StaticText2 = new Label();
            DaysBeforeExam = new Label();
            CloseWindow = new Button();
            AddToBoot = new Button();
            StaticTextOnExam = new Label();
            StaticTextAfterExam = new Label();
            ChangeBackground = new Button();
            OpenFloatingWindow = new Button();
            SuspendLayout();
            // 
            // StaticText
            // 
            StaticText.Anchor = AnchorStyles.Top;
            StaticText.AutoSize = true;
            StaticText.BackColor = Color.Transparent;
            StaticText.Font = new Font("宋体", 63.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            StaticText.Location = new Point(384, 168);
            StaticText.Name = "StaticText";
            StaticText.Size = new Size(553, 85);
            StaticText.TabIndex = 0;
            StaticText.Text = "距离中考还有";
            StaticText.TextAlign = ContentAlignment.MiddleRight;
            StaticText.Click += StaticText_Click;
            // 
            // StaticText2
            // 
            StaticText2.Anchor = AnchorStyles.Top;
            StaticText2.AutoSize = true;
            StaticText2.BackColor = Color.Transparent;
            StaticText2.Font = new Font("宋体", 63.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            StaticText2.Location = new Point(1089, 168);
            StaticText2.Name = "StaticText2";
            StaticText2.Size = new Size(123, 85);
            StaticText2.TabIndex = 2;
            StaticText2.Text = "天";
            StaticText2.Click += label1_Click;
            // 
            // DaysBeforeExam
            // 
            DaysBeforeExam.Anchor = AnchorStyles.Top;
            DaysBeforeExam.AutoSize = true;
            DaysBeforeExam.BackColor = Color.Transparent;
            DaysBeforeExam.Font = new Font("Microsoft YaHei UI", 63.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            DaysBeforeExam.ForeColor = Color.Red;
            DaysBeforeExam.Location = new Point(908, 151);
            DaysBeforeExam.Name = "DaysBeforeExam";
            DaysBeforeExam.Size = new Size(208, 113);
            DaysBeforeExam.TabIndex = 1;
            DaysBeforeExam.Text = "null";
            DaysBeforeExam.Click += DaysBeforeExam_Click;
            // 
            // CloseWindow
            // 
            CloseWindow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CloseWindow.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            CloseWindow.Location = new Point(1371, 536);
            CloseWindow.Name = "CloseWindow";
            CloseWindow.Size = new Size(118, 30);
            CloseWindow.TabIndex = 3;
            CloseWindow.Text = "关闭";
            CloseWindow.Click += CloseWindow_Click;
            // 
            // AddToBoot
            // 
            AddToBoot.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AddToBoot.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            AddToBoot.Location = new Point(1371, 442);
            AddToBoot.Name = "AddToBoot";
            AddToBoot.Size = new Size(118, 53);
            AddToBoot.TabIndex = 4;
            AddToBoot.Text = "添加到开机启动项";
            AddToBoot.Click += AddToBoot_Click;
            // 
            // StaticTextOnExam
            // 
            StaticTextOnExam.Anchor = AnchorStyles.Top;
            StaticTextOnExam.AutoSize = true;
            StaticTextOnExam.BackColor = Color.Transparent;
            StaticTextOnExam.Font = new Font("宋体", 63.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            StaticTextOnExam.Location = new Point(384, 168);
            StaticTextOnExam.Name = "StaticTextOnExam";
            StaticTextOnExam.Size = new Size(983, 85);
            StaticTextOnExam.TabIndex = 5;
            StaticTextOnExam.Text = "今天就是中考日，加油！";
            StaticTextOnExam.TextAlign = ContentAlignment.MiddleRight;
            StaticTextOnExam.Visible = false;
            // 
            // StaticTextAfterExam
            // 
            StaticTextAfterExam.Anchor = AnchorStyles.Top;
            StaticTextAfterExam.AutoSize = true;
            StaticTextAfterExam.BackColor = Color.Transparent;
            StaticTextAfterExam.Font = new Font("宋体", 63.75F, FontStyle.Bold, GraphicsUnit.Point, 134);
            StaticTextAfterExam.Location = new Point(384, 168);
            StaticTextAfterExam.Name = "StaticTextAfterExam";
            StaticTextAfterExam.Size = new Size(1241, 85);
            StaticTextAfterExam.TabIndex = 6;
            StaticTextAfterExam.Text = "中考结束，提前祝你毕业快乐！";
            StaticTextAfterExam.TextAlign = ContentAlignment.MiddleRight;
            StaticTextAfterExam.Visible = false;
            // 
            // ChangeBackground
            // 
            ChangeBackground.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ChangeBackground.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ChangeBackground.Location = new Point(1371, 501);
            ChangeBackground.Name = "ChangeBackground";
            ChangeBackground.Size = new Size(118, 29);
            ChangeBackground.TabIndex = 7;
            ChangeBackground.Text = "切换背景";
            ChangeBackground.Click += ChangeBackground_Click;
            // 
            // OpenFloatingWindow
            // 
            OpenFloatingWindow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            OpenFloatingWindow.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            OpenFloatingWindow.Location = new Point(1371, 408);
            OpenFloatingWindow.Name = "OpenFloatingWindow";
            OpenFloatingWindow.Size = new Size(118, 28);
            OpenFloatingWindow.TabIndex = 8;
            OpenFloatingWindow.Text = "贴靠至右上角";
            OpenFloatingWindow.Visible = false;
            OpenFloatingWindow.Click += OpenFloatingWindow_Click;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1501, 597);
            ControlBox = false;
            Controls.Add(OpenFloatingWindow);
            Controls.Add(ChangeBackground);
            Controls.Add(AddToBoot);
            Controls.Add(DaysBeforeExam);
            Controls.Add(StaticText2);
            Controls.Add(StaticText);
            Controls.Add(CloseWindow);
            Controls.Add(StaticTextAfterExam);
            Controls.Add(StaticTextOnExam);
            FormBorderStyle = FormBorderStyle.None;
            ImeMode = ImeMode.Off;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainPage";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "中考倒计时";
            WindowState = FormWindowState.Maximized;
            Load += MainPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label StaticText2;
        private Label DaysBeforeExam;
        private Button AddToBoot;
        private Label StaticTextOnExam;
        private Label StaticTextAfterExam;
        private Button ChangeBackground;
        private Button OpenFloatingWindow;
    }
}
