namespace 中考倒计时2024
{
    partial class ChooseBackgroundWindow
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
            ChoosePicture0 = new RadioButton();
            ChoosePicture1 = new RadioButton();
            ChoosePicture2 = new RadioButton();
            ChoosePicture3 = new RadioButton();
            ChoosePicture4 = new RadioButton();
            ChoosePicture5 = new RadioButton();
            ChoosePicture6 = new RadioButton();
            ChooseUserPicture = new Button();
            SuspendLayout();
            // 
            // ChoosePicture0
            // 
            ChoosePicture0.Location = new Point(24, 12);
            ChoosePicture0.Name = "ChoosePicture0";
            ChoosePicture0.Size = new Size(159, 35);
            ChoosePicture0.TabIndex = 0;
            ChoosePicture0.Text = "无";
            ChoosePicture0.CheckedChanged += ChoosePicture0_CheckedChanged;
            // 
            // ChoosePicture1
            // 
            ChoosePicture1.Location = new Point(24, 53);
            ChoosePicture1.Name = "ChoosePicture1";
            ChoosePicture1.Size = new Size(159, 35);
            ChoosePicture1.TabIndex = 1;
            ChoosePicture1.Text = "1班";
            ChoosePicture1.CheckedChanged += ChoosePicture1_CheckedChanged;
            // 
            // ChoosePicture2
            // 
            ChoosePicture2.Location = new Point(24, 94);
            ChoosePicture2.Name = "ChoosePicture2";
            ChoosePicture2.Size = new Size(159, 35);
            ChoosePicture2.TabIndex = 2;
            ChoosePicture2.Text = "2班";
            ChoosePicture2.CheckedChanged += ChoosePicture2_CheckedChanged;
            // 
            // ChoosePicture3
            // 
            ChoosePicture3.Location = new Point(24, 135);
            ChoosePicture3.Name = "ChoosePicture3";
            ChoosePicture3.Size = new Size(159, 35);
            ChoosePicture3.TabIndex = 3;
            ChoosePicture3.Text = "3班";
            ChoosePicture3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // ChoosePicture4
            // 
            ChoosePicture4.Location = new Point(24, 176);
            ChoosePicture4.Name = "ChoosePicture4";
            ChoosePicture4.Size = new Size(159, 35);
            ChoosePicture4.TabIndex = 4;
            ChoosePicture4.Text = "4班";
            ChoosePicture4.CheckedChanged += ChoosePicture4_CheckedChanged;
            // 
            // ChoosePicture5
            // 
            ChoosePicture5.Location = new Point(24, 217);
            ChoosePicture5.Name = "ChoosePicture5";
            ChoosePicture5.Size = new Size(159, 35);
            ChoosePicture5.TabIndex = 5;
            ChoosePicture5.Text = "5班";
            ChoosePicture5.CheckedChanged += ChoosePicture5_CheckedChanged;
            // 
            // ChoosePicture6
            // 
            ChoosePicture6.Location = new Point(24, 258);
            ChoosePicture6.Name = "ChoosePicture6";
            ChoosePicture6.Size = new Size(159, 35);
            ChoosePicture6.TabIndex = 6;
            ChoosePicture6.Text = "自定义";
            ChoosePicture6.CheckedChanged += radioButton6_CheckedChanged;
            // 
            // ChooseUserPicture
            // 
            ChooseUserPicture.Enabled = false;
            ChooseUserPicture.Location = new Point(99, 261);
            ChooseUserPicture.Name = "ChooseUserPicture";
            ChooseUserPicture.Size = new Size(70, 29);
            ChooseUserPicture.TabIndex = 7;
            ChooseUserPicture.Text = "浏览";
            ChooseUserPicture.Click += ChooseUserPicture_Click;
            // 
            // ChooseBackgroundWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(195, 302);
            Controls.Add(ChooseUserPicture);
            Controls.Add(ChoosePicture5);
            Controls.Add(ChoosePicture4);
            Controls.Add(ChoosePicture3);
            Controls.Add(ChoosePicture2);
            Controls.Add(ChoosePicture1);
            Controls.Add(ChoosePicture0);
            Controls.Add(ChoosePicture6);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            ImeMode = ImeMode.Off;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChooseBackgroundWindow";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "选择背景";
            TopMost = true;
            FormClosing += ChooseBackgroundWindow_FormClosing;
            FormClosed += ChooseBackgroundWindow_FormClosed;
            Load += Form2_Load;
            ResumeLayout(false);
        }


        #endregion
        RadioButton ChoosePicture0;
        private RadioButton ChoosePicture1;
        private RadioButton ChoosePicture2;
        private RadioButton ChoosePicture3;
        private RadioButton ChoosePicture4;
        private RadioButton ChoosePicture5;
        private RadioButton ChoosePicture6;
        Button ChooseUserPicture;
    }
}