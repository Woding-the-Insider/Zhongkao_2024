using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 中考倒计时2024
{
    public partial class ChooseBackgroundWindow : Form
    {
        public string UserBackgroundPath = "";
        public int BackgroundOption = 0;
        int Result = 0;
        public ChooseBackgroundWindow()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string ConfigPath = Application.UserAppDataPath + @"\options.dat";
            if (!File.Exists(ConfigPath))
            {
                using (StreamWriter sw = File.CreateText(ConfigPath))
                {
                    sw.WriteLine("0");
                }
            }
            string UserBackgroundConfigPath = Application.UserAppDataPath + @"\user.dat";
            
            using (StreamReader sr = File.OpenText(ConfigPath))
            {
                string s;
                s = sr.ReadLine();
                Result = Convert.ToInt32(s);
            }
            if (Result == 0) ChoosePicture0.Checked = true;
            else if (Result == 1) ChoosePicture1.Checked = true;
            else if (Result == 2) ChoosePicture2.Checked = true;
            else if (Result == 3) ChoosePicture3.Checked = true;
            else if (Result == 4) ChoosePicture4.Checked = true;
            else if (Result == 5) ChoosePicture5.Checked = true;
            else ChoosePicture6.Checked = true;
            BackgroundOption = Result;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 6;
            if (ChoosePicture6.Checked) ChooseUserPicture.Enabled = true;
            else ChooseUserPicture.Enabled = false;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 3;
        }

        private void ChooseBackgroundWindow_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void ChoosePicture0_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 0;
        }

        private void ChoosePicture1_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 1;
        }

        private void ChoosePicture2_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 2;
        }

        private void ChoosePicture4_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 4;
        }

        private void ChoosePicture5_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundOption = 5;
        }

        private void ChooseUserPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;
            dialog.Title = "请选择图片";
            dialog.Filter = "图像文件(*.jpg;*.jpg;*.jpeg;*.gif;*.png)|*.jpg;*.jpeg;*.gif;*.png";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                UserBackgroundPath = dialog.FileName;
                MessageBox.Show("成功选择了图片", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("未选择图片", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChooseBackgroundWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            string ConfigPath = Application.UserAppDataPath + @"\options.dat";
            string UserBackgroundConfigPath = Application.UserAppDataPath + @"\user.dat";
            using (StreamWriter sw = File.CreateText(ConfigPath))
            {
                sw.WriteLine(BackgroundOption.ToString());
            }
            using (StreamWriter sw = File.CreateText(UserBackgroundConfigPath))
            {
                sw.WriteLine(UserBackgroundPath);
            }
            if (UserBackgroundPath != ""&&BackgroundOption==6||BackgroundOption!=Result)
            {
                MessageBox.Show("重启程序后生效", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

}
