using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 1: Otopark Otomasyonu Anasayfa ───────────────────────────────
    // Resimde: Başlık + otopark fotoğrafı (PictureBox) + 3 buton:
    //   "Apartman Sakini Kayıt" | "Otopark'dan Çıkış Yap" | "Araç Durumu"
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        // ── Apartman Sakini Kayıt → OtoparkKayit formu
        private void btnKayit_Click(object sender, EventArgs e)
        {
            OtoparkKayit frm = new OtoparkKayit();
            frm.ShowDialog();
        }

        // ── Otopark'dan Çıkış Yap → OtoparkYeriSec formu
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            OtoparkYeriSec frm = new OtoparkYeriSec();
            frm.ShowDialog();
        }

        // ── Araç Durumu → AracOtoparkYerleri formu
        private void btnAracDurumu_Click(object sender, EventArgs e)
        {
            AracOtoparkYerleri frm = new AracOtoparkYerleri();
            frm.ShowDialog();
        }

        private void InitializeComponent()
        {
            this.lblBaslik   = new System.Windows.Forms.Label();
            this.picOtopark  = new System.Windows.Forms.PictureBox();
            this.btnKayit    = new System.Windows.Forms.Button();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnAracDurumu = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.picOtopark)).BeginInit();
            this.SuspendLayout();

            // ── lblBaslik ──────────────────────────────────────────────
            this.lblBaslik.AutoSize  = false;
            this.lblBaslik.Font      = new Font("Arial", 16F, FontStyle.Bold);
            this.lblBaslik.Location  = new Point(12, 12);
            this.lblBaslik.Size      = new Size(860, 36);
            this.lblBaslik.Text      = "Otopark Otomasyonu Anasayfa";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            // ── picOtopark ─────────────────────────────────────────────
            // Gerçek uygulamada buraya bir otopark resmi yüklenecek.
            // Şimdi SizeMode = Zoom ve placeholder rengi kullanıyoruz.
            this.picOtopark.BackColor  = Color.DarkGray;
            this.picOtopark.Location   = new Point(180, 60);
            this.picOtopark.Name       = "picOtopark";
            this.picOtopark.Size       = new Size(480, 200);
            this.picOtopark.SizeMode   = PictureBoxSizeMode.Zoom;
            this.picOtopark.BorderStyle = BorderStyle.FixedSingle;
            // İtalik yazı üstüne bindirmek için Paint olayı
            this.picOtopark.Paint += new PaintEventHandler(picOtopark_Paint);

            // ── btnKayit ───────────────────────────────────────────────
            this.btnKayit.Location = new Point(60, 290);
            this.btnKayit.Size     = new Size(180, 36);
            this.btnKayit.Text     = "Apartman Sakini Kayıt";
            this.btnKayit.Click   += new EventHandler(this.btnKayit_Click);

            // ── btnCikisYap ────────────────────────────────────────────
            this.btnCikisYap.Location = new Point(320, 290);
            this.btnCikisYap.Size     = new Size(200, 36);
            this.btnCikisYap.Text     = "Otopark'dan Çıkış Yap";
            this.btnCikisYap.Click   += new EventHandler(this.btnCikisYap_Click);

            // ── btnAracDurumu ──────────────────────────────────────────
            this.btnAracDurumu.Location = new Point(600, 290);
            this.btnAracDurumu.Size     = new Size(180, 36);
            this.btnAracDurumu.Text     = "Araç Durumu";
            this.btnAracDurumu.Click   += new EventHandler(this.btnAracDurumu_Click);

            // ── Form ───────────────────────────────────────────────────
            this.BackColor            = SystemColors.Control;
            this.ClientSize           = new Size(880, 360);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.picOtopark);
            this.Controls.Add(this.btnKayit);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.btnAracDurumu);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "AnaSayfa";
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.Text            = "Otopark Otomasyonu Anasayfa";

            ((System.ComponentModel.ISupportInitialize)(this.picOtopark)).EndInit();
            this.ResumeLayout(false);
        }

        // ── PictureBox üzerine "OTOPARK\nOTOMASYONU" italik yaz ──────
        private void picOtopark_Paint(object sender, PaintEventArgs e)
        {
            string line1 = "OTOPARK";
            string line2 = "OTOMASYONU";
            using (Font f = new Font("Arial", 20F, FontStyle.Bold | FontStyle.Italic))
            using (Brush b = new SolidBrush(Color.FromArgb(200, Color.Yellow)))
            {
                SizeF s1 = e.Graphics.MeasureString(line1, f);
                SizeF s2 = e.Graphics.MeasureString(line2, f);
                float x1 = (picOtopark.Width - s1.Width) / 2f;
                float x2 = (picOtopark.Width - s2.Width) / 2f;
                float y  = picOtopark.Height - s1.Height - s2.Height - 10;
                e.Graphics.DrawString(line1, f, b, x1, y);
                e.Graphics.DrawString(line2, f, b, x2, y + s1.Height);
            }
        }

        private System.Windows.Forms.Label      lblBaslik;
        private System.Windows.Forms.PictureBox picOtopark;
        private System.Windows.Forms.Button     btnKayit;
        private System.Windows.Forms.Button     btnCikisYap;
        private System.Windows.Forms.Button     btnAracDurumu;
    }
}
