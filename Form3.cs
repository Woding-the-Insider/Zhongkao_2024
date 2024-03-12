namespace 中考倒计时2024
{
	public partial class FloatingWindow : Form
	{
		public FloatingWindow()
		{
			int ScreenWidth = Screen.PrimaryScreen.WorkingArea.Width;
			int x = ScreenWidth - 960;// Width = 960
			int y = 0;
			this.Location = new Point(x, y);
			int CurrentDay = DateTime.Now.DayOfYear;
			var TargetDatetime = new DateTime(2024, 6, 15);
			int TargetDay = TargetDatetime.DayOfYear;
			int Distance = TargetDay - CurrentDay;
			InitializeComponent();
			DaysBeforeExam.Text = Distance.ToString();

		}

		private void FloatingWindow_Load(object sender, EventArgs e)
		{

		}

		private void CloseWindow_Click(object sender, EventArgs e)
		{
			Application.Exit();

		}

		private void CloseFloatingWindow_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
