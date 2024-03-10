using Microsoft.Win32;
using System.Resources;
using 中考倒计时2024.Properties;

namespace 中考倒计时2024
{
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void MainPage_Load(object sender, EventArgs e)
        {
            string UserBackgroundPath = "";
            BackgroundImageLayout = ImageLayout.Stretch;
            string UserBackgroundConfigPath = Application.UserAppDataPath + @"\user.dat";
            if (!File.Exists(UserBackgroundConfigPath))
            {
                using (StreamWriter sw = File.CreateText(UserBackgroundConfigPath))
                {
                    sw.WriteLine("");
                }
            }
            using (StreamReader sr = File.OpenText(UserBackgroundConfigPath))
            {
                string s;
                s = sr.ReadLine();
                UserBackgroundPath = s;
            }
            string ConfigPath = Application.UserAppDataPath + @"\options.dat";
            if (!File.Exists(ConfigPath))
            {
                using (StreamWriter sw = File.CreateText(ConfigPath))
                {
                    sw.WriteLine("0");
                }
            }
            int Result = 0;
            using (StreamReader sr = File.OpenText(ConfigPath))
            {
                string s;
                s = sr.ReadLine();
                Result = Convert.ToInt32(s);
            }
            if (Result == 0) BackgroundImage = null;
            else if (Result == 1) BackgroundImage = null;
            else if (Result == 2) BackgroundImage = Resources.class2;
            else if (Result == 3) BackgroundImage = null;
            else if (Result == 4) BackgroundImage = null;
            else if (Result == 5) BackgroundImage = null;
            else
            {
                if (UserBackgroundPath != "") BackgroundImage = new Bitmap(UserBackgroundPath);
                else BackgroundImage = null;
            }
            //System.Windows.Forms.Timer CloseTimer = new System.Windows.Forms.Timer();
            //CloseTimer.Interval = 1800000; //30分钟
            //CloseTimer.Tick += new EventHandler(CloseTimer_Tick);
            //CloseTimer.Start();
            DaysBeforeExam.Visible = true;
            StaticText.Visible = true;
            StaticText2.Visible = true;
            StaticTextOnExam.Visible = false;
            StaticTextAfterExam.Visible = false;
            int CurrentDay = DateTime.Now.DayOfYear;
            var TargetDatetime = new DateTime(2024, 6, 15);
            int TargetDay = TargetDatetime.DayOfYear;
            int Distance = TargetDay - CurrentDay;
            if (Distance > 0)
            {
                DaysBeforeExam.Text = Distance.ToString();
                OpenFloatingWindow.Visible = true;
            }
            else if (Distance >= -1)
            {
                DaysBeforeExam.Visible = false;
                StaticText.Visible = false;
                StaticText2.Visible = false;
                StaticTextOnExam.Visible = true;
                StaticTextAfterExam.Visible = false;
            }
            else
            {
                DaysBeforeExam.Visible = false;
                StaticText.Visible = false;
                StaticText2.Visible = false;
                StaticTextOnExam.Visible = false;
                StaticTextAfterExam.Visible = true;
            }
        }

        private void StaticText_Click(object sender, EventArgs e)
        {

        }
        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DaysBeforeExam_Click(object sender, EventArgs e)
        {

        }

        private void CloseWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AddToBoot_Click(object sender, EventArgs e)
        {
            try
            {
                RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                registryKey.SetValue("Zhongkao2024", Application.ExecutablePath);
                MessageBox.Show("已成功添加开机启动项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("添加开机启动项失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }

        }

        private void ChangeBackground_Click(object sender, EventArgs e)
        {
            var NewWindow = new ChooseBackgroundWindow();
            NewWindow.ShowDialog();
        }

        private void OpenFloatingWindow_Click(object sender, EventArgs e)
        {
            this.Hide();
            var NewWindow = new FloatingWindow();
            NewWindow.ShowDialog();
            try
            {
                this.Show();
            }
            catch (System.ObjectDisposedException)
            {
                
            }
            
        }
    }
}
