using System.Drawing.Drawing2D;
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
            if (!isLogging)
            {
                return;
            }

            AddLog("--- Kayıt durduruldu ---");

            isLogging = false;
            lblStatus.Text = "Durum: Kapalı";
            lblStatus.ForeColor = Color.FromArgb(230, 50, 60);

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // Zaten kayıt açıksa tekrar başlatma (aynı satır iki kez yazılmasın)
            if (isLogging)
            {
                return;
            }

            isLogging = true;
            lblStatus.Text = "Durum: Kayıt açık";
            lblStatus.ForeColor = Color.LightGreen;

            // Listeye "kayıt başladı" satırı ekle
            AddLog("--- Kayıt başladı ---");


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

        // Butonun köşelerini yuvarlatır
        private void MakeRounded(Button button, int radius)
        {
            // Yuvarlak şekli çizmek için boş bir yol oluştur
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            // Butonun 4 köşesine birer çeyrek daire (yay) çiz
            path.AddArc(0, 0, d, d, 180, 90);                                        // sol üst
            path.AddArc(button.Width - d, 0, d, d, 270, 90);                         // sağ üst
            path.AddArc(button.Width - d, button.Height - d, d, d, 0, 90);           // sağ alt
            path.AddArc(0, button.Height - d, d, d, 90, 90);                         // sol alt
            path.CloseFigure();

            // Butonun şeklini bu yuvarlak yol yap
            button.Region = new Region(path);
        }

        // Butona yazının önüne küçük bir ikon ekler
        private void AddIcon(Button button, string icon)
        {
            // İkon için 24x20 boyutunda boş, şeffaf bir resim oluştur
            Bitmap image = new Bitmap(24, 20);

            using (Graphics g = Graphics.FromImage(image))
            {
                // Kenarları yumuşak çizilsin
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Windows'un kendi ikon yazı tipini kullan
                using (Font iconFont = new Font("Segoe MDL2 Assets", 11))
                {
                    // İkonu beyaz renkle resmin üstüne çiz
                    g.DrawString(icon, iconFont, Brushes.White, 0, 1);
                }
            }

            // Resmi butona koy: önce ikon, sonra yazı, ikisi de ortada
            button.Image = image;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Butonları yerleştir ve yuvarlat
            LayoutButtons();

            // Butonlara ikon ekle
            AddIcon(btnStart, "\uE768");  // oynat ▶
            AddIcon(btnStop, "\uE71A");   // durdur ■
            AddIcon(btnClear, "\uE74D");  // çöp kutusu
            AddIcon(btnSave, "\uE74E");   // disket (kaydet)
        }

        private void pnlLog_Paint(object sender, PaintEventArgs e)
        {
            // Panelin kenarına ince açık mavi bir çerçeve çiz
            using (Pen pen = new Pen(Color.FromArgb(59, 90, 154), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnlLog.Width - 1, pnlLog.Height - 1);
            }
        }

        private void pnlLog_Resize(object sender, EventArgs e)
        {
            // Panel büyüyüp küçülünce çerçeveyi yeniden çiz
            pnlLog.Invalidate();
        }
        // Butonları panelin altına, panel genişliğine göre yerleştirir
        private void LayoutButtons()
        {
            // Pencere küçültülmüşse (görev çubuğunda) hiçbir şey yapma
            if (WindowState == FormWindowState.Minimized)
            {
                return;
            }

            int gap = 20;                              // butonlar arası boşluk
            int left = pnlLog.Left;                    // panelin sol kenarı
            int width = (pnlLog.Width - gap) / 2;      // her buton panelin yarısı kadar
            int top1 = pnlLog.Bottom + 35;             // 1. satır: panelin 20 px altı
            int top2 = top1 + btnStart.Height + gap;   // 2. satır: 1. satırın altı

            // Her butonu yerine koy (sol, üst, genişlik, yükseklik)
            btnStart.SetBounds(left, top1, width, btnStart.Height);
            btnStop.SetBounds(left + width + gap, top1, width, btnStop.Height);
            btnClear.SetBounds(left, top2, width, btnClear.Height);
            btnSave.SetBounds(left + width + gap, top2, width, btnSave.Height);

            // Boyut değişti, köşeleri yeniden yuvarlat
            MakeRounded(btnStart, btnStart.Height / 2);
            MakeRounded(btnStop, btnStop.Height / 2);
            MakeRounded(btnClear, btnClear.Height / 2);
            MakeRounded(btnSave, btnSave.Height / 2);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            LayoutButtons();
        }
    }
}
