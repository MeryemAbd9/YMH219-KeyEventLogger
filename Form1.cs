namespace YMH_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private bool isLogging=false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
           isLogging=false;
            lblStatus.Text = "Durum: Kapalı";
            lblStatus.ForeColor = Color.Red;

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            isLogging=true;
            lblStatus.Text = "Durum: Kayıt açık";
            lblStatus.ForeColor = Color.Green;
        }
    }
}
