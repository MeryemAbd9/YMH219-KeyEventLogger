namespace YMH_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private bool isLogging = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            isLogging = false;
            lblStatus.Text = "Durum: Kapalı";
            lblStatus.ForeColor = Color.Red;

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            isLogging = true;
            lblStatus.Text = "Durum: Kayıt açık";
            lblStatus.ForeColor = Color.Green;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Shift, Ctrl ve Alt tek başına kaydedilmesin (yardımcı tuşlar)
            if (e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.Menu)
            {
                return;
            }

            // Karakter yazan tuşlar KeyPress'te kaydediliyor, burada tekrar yazma
            if (IsCharacterKey(e.KeyCode))
            {
                return;
            }
            AddLog(e.KeyCode.ToString());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lstLog.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.");
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = "tus_kayitlari.txt";


            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(dialog.FileName))
                    {
                        foreach (var item in lstLog.Items)
                        {
                            writer.WriteLine(item);
                        }
                    }
                    MessageBox.Show("Kayıtlar kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
        private void AddLog(string text)
        {
            if (!isLogging)
            {
                return;
            }

            string time = DateTime.Now.ToString("HH:mm:ss");
            lstLog.Items.Add(time + " - " + text);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || e.KeyChar == ' ')
            {
                return;
            }

            AddLog(e.KeyChar.ToString());
        }
        private bool IsCharacterKey(Keys key)
        {
            if (key >= Keys.A && key <= Keys.Z) return true;
            if (key >= Keys.D0 && key <= Keys.D9) return true;
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9) return true;
            if (key.ToString().StartsWith("Oem")) return true;
            return false;
        }
    }
}
