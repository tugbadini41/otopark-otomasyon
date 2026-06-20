using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 4: Araç Otopark Yerleri ──────────────────────────────────────
    // Resimde:
    //   • "OTOPARK GİRİŞ" başlığı (üstte, ortada)
    //   • 10 adet YEŞİL buton: Parkyeri-1 ... Parkyeri-10 (2 sütun, 5 satır)
    //   • "OTOPARK ÇIKIŞ" başlığı (ortada, altlarda)
    //   • Sol alt → "Geri" mor | Sağ alt → "Çıkış" mor
    //
    // Buton rengi: Yeşil = BOŞ, Kırmızı = DOLU
    public partial class AracOtoparkYerleri : Form
    {
        // 10 park yeri butonu dizisi
        private Button[] parkButonlari = new Button[10];

        public AracOtoparkYerleri()
        {
            InitializeComponent();
        }

        private void AracOtoparkYerleri_Load(object sender, EventArgs e)
        {
            ParkYerleriniGuncelle();
        }

        // ── Park yerlerinin durumuna göre buton renklerini güncelle ─────────
        private void ParkYerleriniGuncelle()
        {
            DataTable dt = DbHelper.ExecuteProcedure("arac_durumu_göster");
            foreach (DataRow row in dt.Rows)
            {
                string parkYeri = row["park_yeri"].ToString();   // "Parkyeri-1"
                string durum    = row["durumu"].ToString();       // "BOŞ" veya "DOLU"

                // Parkyeri-1 → index 0, Parkyeri-2 → index 1 ...
                if (parkYeri.StartsWith("Parkyeri-"))
                {
                    if (int.TryParse(parkYeri.Replace("Parkyeri-", ""), out int no))
                    {
                        int idx = no - 1;
                        if (idx >= 0 && idx < 10)
                        {
                            parkButonlari[idx].BackColor = durum == "DOLU"
                                ? Color.Red
                                : Color.Lime;
                            parkButonlari[idx].ForeColor = Color.Black;
                        }
                    }
                }
            }
        }

        // ── Park yeri butonuna tıklanınca detay göster ───────────────────────
        private void ParkButonu_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string parkYeri = btn.Text; // "Parkyeri-1"

            SqlParameter[] prm = { new SqlParameter("@park_yeri", parkYeri) };
            DataTable dt = DbHelper.ExecuteProcedure("arac_sahibi_parkyeri_secimi", prm);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                string bilgi = $"Park Yeri : {parkYeri}\n" +
                               $"TC        : {r["tc_kimlik"]}\n" +
                               $"Ad Soyad  : {r["ad"]} {r["soyad"]}\n" +
                               $"Plaka     : {r["plaka_no"]}\n" +
                               $"Marka     : {r["arac_marka"]}\n" +
                               $"Renk      : {r["arac_renk"]}";
                MessageBox.Show(bilgi, "Park Yeri Bilgisi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"{parkYeri} şu anda BOŞtur.", "Park Yeri Bilgisi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Geri / Çıkış ────────────────────────────────────────────────────
        private void btnGeri_Click(object sender, EventArgs e)  { this.Close(); }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // ══════════════════════════════════════════════════════════════════
        //  InitializeComponent — Resim 4'e birebir uygun (10 yeşil buton)
        // ══════════════════════════════════════════════════════════════════
        private void InitializeComponent()
        {
            this.lblGiris  = new System.Windows.Forms.Label();
            this.lblCikis  = new System.Windows.Forms.Label();
            this.btnGeri   = new System.Windows.Forms.Button();
            this.btnCikis  = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ── "OTOPARK GİRİŞ" başlığı ───────────────────────────────
            this.lblGiris.AutoSize  = false;
            this.lblGiris.Font      = new Font("Arial", 13F, FontStyle.Bold);
            this.lblGiris.Location  = new Point(0, 14);
            this.lblGiris.Size      = new Size(860, 30);
            this.lblGiris.Text      = "OTOPARK GİRİŞ";
            this.lblGiris.TextAlign = ContentAlignment.MiddleCenter;

            // ── 10 park yeri butonu — 2 sütun x 5 satır ──────────────
            // Sol sütun:  Parkyeri-1  ... Parkyeri-5   (x=120)
            // Sağ sütun:  Parkyeri-6  ... Parkyeri-10  (x=490)
            int btnW = 200, btnH = 38, btnGap = 52;
            int leftX = 120, rightX = 490, startY = 54;

            for (int i = 0; i < 10; i++)
            {
                parkButonlari[i] = new Button();
                parkButonlari[i].Text      = $"Parkyeri-{i + 1}";
                parkButonlari[i].Size      = new Size(btnW, btnH);
                parkButonlari[i].BackColor = Color.Lime;   // varsayılan BOŞ = yeşil
                parkButonlari[i].ForeColor = Color.Black;
                parkButonlari[i].Font      = new Font("Arial", 9F, FontStyle.Bold);
                parkButonlari[i].FlatStyle = FlatStyle.Flat;
                parkButonlari[i].FlatAppearance.BorderColor = Color.DarkGreen;
                parkButonlari[i].FlatAppearance.BorderSize  = 1;
                parkButonlari[i].Click    += new EventHandler(this.ParkButonu_Click);

                // Sol sütun: 0-4 → Parkyeri-1..5
                // Sağ sütun: 5-9 → Parkyeri-6..10
                if (i < 5)
                    parkButonlari[i].Location = new Point(leftX, startY + i * btnGap);
                else
                    parkButonlari[i].Location = new Point(rightX, startY + (i - 5) * btnGap);

                this.Controls.Add(parkButonlari[i]);
            }

            // ── "OTOPARK ÇIKIŞ" başlığı ───────────────────────────────
            this.lblCikis.AutoSize  = false;
            this.lblCikis.Font      = new Font("Arial", 13F, FontStyle.Bold);
            this.lblCikis.Location  = new Point(0, 320);
            this.lblCikis.Size      = new Size(860, 30);
            this.lblCikis.Text      = "OTOPARK ÇIKIŞ";
            this.lblCikis.TextAlign = ContentAlignment.MiddleCenter;

            // ── Geri + Çıkış — mor ────────────────────────────────────
            Color mor = Color.FromArgb(102, 0, 153);
            this.btnGeri.Location  = new Point(20, 375);  this.btnGeri.Size  = new Size(90, 36); this.btnGeri.Text  = "Geri";  this.btnGeri.BackColor  = mor; this.btnGeri.ForeColor  = Color.White; this.btnGeri.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnGeri.FlatStyle = FlatStyle.Flat; this.btnGeri.Click  += new EventHandler(this.btnGeri_Click);
            this.btnCikis.Location = new Point(750, 375); this.btnCikis.Size = new Size(90, 36); this.btnCikis.Text = "Çıkış"; this.btnCikis.BackColor = mor; this.btnCikis.ForeColor = Color.White; this.btnCikis.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnCikis.FlatStyle = FlatStyle.Flat; this.btnCikis.Click += new EventHandler(this.btnCikis_Click);

            // ── Form ──────────────────────────────────────────────────
            this.BackColor    = Color.LightGray;
            this.ClientSize   = new Size(860, 430);
            this.Controls.Add(this.lblGiris);
            this.Controls.Add(this.lblCikis);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox    = false;
            this.Name           = "AracOtoparkYerleri";
            this.StartPosition  = FormStartPosition.CenterScreen;
            this.Text           = "Araç Otopark Yerleri";
            this.Load          += new EventHandler(this.AracOtoparkYerleri_Load);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label  lblGiris, lblCikis;
        private System.Windows.Forms.Button btnGeri, btnCikis;
    }
}
