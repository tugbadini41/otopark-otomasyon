using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 2: Otopark Kayıt ─────────────────────────────────────────────
    // Sol GroupBox  → Araç Sahibi: TC, Ad, Soyad, Telefon No
    // Sağ GroupBox  → Araç Sahibi Aracı: Plaka, Marka (combo + "+"), Araç Rengi (combo + "+"), Park Yeri (combo)
    // Alt butonlar  → Kayıt Ol | Güncelle
    // Alt köşeler   → Geri (mor) | Çıkış (mor)
    public partial class OtoparkKayit : Form
    {
        public OtoparkKayit()
        {
            InitializeComponent();
        }

        private void OtoparkKayit_Load(object sender, EventArgs e)
        {
            MarkalariYukle();
            RenkleriYukle();
            BosParkyerleriniYukle();
        }

        // ── ComboBox Yükleme ──────────────────────────────────────────────
        private void MarkalariYukle()
        {
            DataTable dt = DbHelper.ExecuteProcedure("markabilgileri");
            cmbMarka.DataSource    = null;
            cmbMarka.DataSource    = dt;
            cmbMarka.DisplayMember = "marka";
            cmbMarka.ValueMember   = "marka";
            if (cmbMarka.Items.Count > 0) cmbMarka.SelectedIndex = 0;
        }

        private void RenkleriYukle()
        {
            DataTable dt = DbHelper.ExecuteProcedure("renkbilgileri");
            cmbRenk.DataSource    = null;
            cmbRenk.DataSource    = dt;
            cmbRenk.DisplayMember = "renk";
            cmbRenk.ValueMember   = "renk";
            if (cmbRenk.Items.Count > 0) cmbRenk.SelectedIndex = 0;
        }

        private void BosParkyerleriniYukle()
        {
            DataTable dt = DbHelper.ExecuteProcedure("park_yeri_bos");
            cmbParkYeri.DataSource    = null;
            cmbParkYeri.DataSource    = dt;
            cmbParkYeri.DisplayMember = "park_yeri";
            cmbParkYeri.ValueMember   = "park_yeri";
            if (cmbParkYeri.Items.Count > 0) cmbParkYeri.SelectedIndex = 0;
        }

        // ── "+" Butonları: yeni Marka / Renk ekle ────────────────────────
        private void btnMarkaEkle_Click(object sender, EventArgs e)
        {
            MarkaForm frm = new MarkaForm();
            frm.ShowDialog();
            MarkalariYukle();   // listeyi yenile
        }

        private void btnRenkEkle_Click(object sender, EventArgs e)
        {
            RenkForm frm = new RenkForm();
            frm.ShowDialog();
            RenkleriYukle();    // listeyi yenile
        }

        // ── Kayıt Ol ─────────────────────────────────────────────────────
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;

            SqlParameter[] prm = {
                new SqlParameter("@tc_kimlik",    txtTC.Text.Trim()),
                new SqlParameter("@ad",           txtAd.Text.Trim()),
                new SqlParameter("@soyad",        txtSoyad.Text.Trim()),
                new SqlParameter("@cep_telefonu", txtTelefon.Text.Trim()),
                new SqlParameter("@plaka_no",     txtPlaka.Text.Trim()),
                new SqlParameter("@arac_marka",   cmbMarka.Text),
                new SqlParameter("@arac_renk",    cmbRenk.Text),
                new SqlParameter("@park_yeri",    cmbParkYeri.Text)
            };
            DbHelper.ExecuteNonQuery("arac_sahibi_kayit", prm);

            // Park yerini DOLU yap
            SqlParameter[] prmDurum = { new SqlParameter("@park_yeri", cmbParkYeri.Text) };
            DbHelper.ExecuteNonQuery("aracdurumu_güncelle", prmDurum);

            MessageBox.Show("Kayıt başarıyla tamamlandı!", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            BosParkyerleriniYukle();
        }

        // ── Güncelle ─────────────────────────────────────────────────────
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTC.Text))
            {
                MessageBox.Show("Güncellenecek TC kimlik numarasını girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlParameter[] prm = {
                new SqlParameter("@tc_kimlik",    txtTC.Text.Trim()),
                new SqlParameter("@ad",           txtAd.Text.Trim()),
                new SqlParameter("@soyad",        txtSoyad.Text.Trim()),
                new SqlParameter("@cep_telefonu", txtTelefon.Text.Trim()),
                new SqlParameter("@plaka_no",     txtPlaka.Text.Trim()),
                new SqlParameter("@arac_marka",   cmbMarka.Text),
                new SqlParameter("@arac_renk",    cmbRenk.Text)
            };
            DbHelper.ExecuteNonQuery("arac_sahibi_güncelle", prm);

            MessageBox.Show("Bilgiler güncellendi!", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
        }

        // ── Geri ─────────────────────────────────────────────────────────
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Çıkış ────────────────────────────────────────────────────────
        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // ── Yardımcı ──────────────────────────────────────────────────────
        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtTC.Text) || txtTC.Text.Length != 11)
            { MessageBox.Show("TC Kimlik numarası 11 hane olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTC.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            { MessageBox.Show("Ad boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAd.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            { MessageBox.Show("Soyad boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            { MessageBox.Show("Plaka boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (cmbParkYeri.Items.Count == 0)
            { MessageBox.Show("Boş park yeri bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void Temizle()
        {
            txtTC.Text = txtAd.Text = txtSoyad.Text = txtTelefon.Text = txtPlaka.Text = "";
        }

        // ══════════════════════════════════════════════════════════════════
        //  InitializeComponent — Resim 2'ye birebir uygun layout
        // ══════════════════════════════════════════════════════════════════
        private void InitializeComponent()
        {
            // Kontroller
            this.grpSahibi    = new System.Windows.Forms.GroupBox();
            this.lblTC        = new System.Windows.Forms.Label();
            this.txtTC        = new System.Windows.Forms.TextBox();
            this.lblAd        = new System.Windows.Forms.Label();
            this.txtAd        = new System.Windows.Forms.TextBox();
            this.lblSoyad     = new System.Windows.Forms.Label();
            this.txtSoyad     = new System.Windows.Forms.TextBox();
            this.lblTelefon   = new System.Windows.Forms.Label();
            this.txtTelefon   = new System.Windows.Forms.TextBox();

            this.grpArac      = new System.Windows.Forms.GroupBox();
            this.lblPlaka     = new System.Windows.Forms.Label();
            this.txtPlaka     = new System.Windows.Forms.TextBox();
            this.lblMarka     = new System.Windows.Forms.Label();
            this.cmbMarka     = new System.Windows.Forms.ComboBox();
            this.btnMarkaEkle = new System.Windows.Forms.Button();
            this.lblRenk      = new System.Windows.Forms.Label();
            this.cmbRenk      = new System.Windows.Forms.ComboBox();
            this.btnRenkEkle  = new System.Windows.Forms.Button();
            this.lblParkYeri  = new System.Windows.Forms.Label();
            this.cmbParkYeri  = new System.Windows.Forms.ComboBox();

            this.btnKayitOl   = new System.Windows.Forms.Button();
            this.btnGuncelle  = new System.Windows.Forms.Button();
            this.btnGeri      = new System.Windows.Forms.Button();
            this.btnCikis     = new System.Windows.Forms.Button();

            this.grpSahibi.SuspendLayout();
            this.grpArac.SuspendLayout();
            this.SuspendLayout();

            // ── grpSahibi (sol) ──────────────────────────────────────
            this.grpSahibi.Location = new Point(20, 20);
            this.grpSahibi.Size     = new Size(340, 210);
            this.grpSahibi.Text     = "Araç Sahibi";

            int lx = 10, tx = 90, tw = 220, gap = 36, sy = 30;

            AddLabel(grpSahibi, "TC",         lx, sy);
            this.txtTC.Location = new Point(tx, sy - 3); this.txtTC.Size = new Size(tw, 22); this.txtTC.MaxLength = 11;
            grpSahibi.Controls.Add(this.txtTC); sy += gap;

            AddLabel(grpSahibi, "Ad",         lx, sy);
            this.txtAd.Location = new Point(tx, sy - 3); this.txtAd.Size = new Size(tw, 22);
            grpSahibi.Controls.Add(this.txtAd); sy += gap;

            AddLabel(grpSahibi, "Soyad",      lx, sy);
            this.txtSoyad.Location = new Point(tx, sy - 3); this.txtSoyad.Size = new Size(tw, 22);
            grpSahibi.Controls.Add(this.txtSoyad); sy += gap;

            AddLabel(grpSahibi, "Telefon No", lx, sy);
            this.txtTelefon.Location = new Point(tx, sy - 3); this.txtTelefon.Size = new Size(tw, 22);
            grpSahibi.Controls.Add(this.txtTelefon);

            // ── grpArac (sağ) ─────────────────────────────────────────
            this.grpArac.Location = new Point(380, 20);
            this.grpArac.Size     = new Size(420, 210);
            this.grpArac.Text     = "Araç Sahibi Aracı";

            int ax = 10, atx = 90, atw = 240, ay = 30;
            int btnW = 26, btnH = 22;

            AddLabel(grpArac, "Plaka",      ax, ay);
            this.txtPlaka.Location = new Point(atx, ay - 3); this.txtPlaka.Size = new Size(atw, 22); this.txtPlaka.CharacterCasing = CharacterCasing.Upper;
            grpArac.Controls.Add(this.txtPlaka); ay += gap;

            AddLabel(grpArac, "Marka",      ax, ay);
            this.cmbMarka.Location      = new Point(atx, ay - 3); this.cmbMarka.Size = new Size(atw, 22); this.cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
            this.btnMarkaEkle.Location  = new Point(atx + atw + 4, ay - 3); this.btnMarkaEkle.Size = new Size(btnW, btnH); this.btnMarkaEkle.Text = "+"; this.btnMarkaEkle.Font = new Font("Arial", 10F, FontStyle.Bold); this.btnMarkaEkle.Click += new EventHandler(this.btnMarkaEkle_Click);
            grpArac.Controls.Add(this.cmbMarka); grpArac.Controls.Add(this.btnMarkaEkle); ay += gap;

            AddLabel(grpArac, "Araç Rengi", ax, ay);
            this.cmbRenk.Location      = new Point(atx, ay - 3); this.cmbRenk.Size = new Size(atw, 22); this.cmbRenk.DropDownStyle = ComboBoxStyle.DropDownList;
            this.btnRenkEkle.Location  = new Point(atx + atw + 4, ay - 3); this.btnRenkEkle.Size = new Size(btnW, btnH); this.btnRenkEkle.Text = "+"; this.btnRenkEkle.Font = new Font("Arial", 10F, FontStyle.Bold); this.btnRenkEkle.Click += new EventHandler(this.btnRenkEkle_Click);
            grpArac.Controls.Add(this.cmbRenk); grpArac.Controls.Add(this.btnRenkEkle); ay += gap;

            AddLabel(grpArac, "Park Yeri",  ax, ay);
            this.cmbParkYeri.Location  = new Point(atx, ay - 3); this.cmbParkYeri.Size = new Size(atw, 22); this.cmbParkYeri.DropDownStyle = ComboBoxStyle.DropDownList;
            grpArac.Controls.Add(this.cmbParkYeri);

            // ── Alt butonlar ──────────────────────────────────────────
            // Kayıt Ol + Güncelle — ortada
            this.btnKayitOl.Location  = new Point(230, 250); this.btnKayitOl.Size = new Size(90, 28); this.btnKayitOl.Text = "Kayıt Ol"; this.btnKayitOl.Click += new EventHandler(this.btnKayitOl_Click);
            this.btnGuncelle.Location = new Point(360, 250); this.btnGuncelle.Size = new Size(90, 28); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new EventHandler(this.btnGuncelle_Click);

            // Geri (sol alt, mor) + Çıkış (sağ alt, mor)
            Color mor = Color.FromArgb(102, 0, 153);
            this.btnGeri.Location  = new Point(20, 305);  this.btnGeri.Size  = new Size(90, 34); this.btnGeri.Text  = "Geri";  this.btnGeri.BackColor  = mor; this.btnGeri.ForeColor  = Color.White; this.btnGeri.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnGeri.FlatStyle = FlatStyle.Flat; this.btnGeri.Click  += new EventHandler(this.btnGeri_Click);
            this.btnCikis.Location = new Point(710, 305); this.btnCikis.Size = new Size(90, 34); this.btnCikis.Text = "Çıkış"; this.btnCikis.BackColor = mor; this.btnCikis.ForeColor = Color.White; this.btnCikis.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnCikis.FlatStyle = FlatStyle.Flat; this.btnCikis.Click += new EventHandler(this.btnCikis_Click);

            // ── Form ──────────────────────────────────────────────────
            this.BackColor    = SystemColors.Control;
            this.ClientSize   = new Size(820, 360);
            this.Controls.Add(this.grpSahibi);
            this.Controls.Add(this.grpArac);
            this.Controls.Add(this.btnKayitOl);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox    = false;
            this.Name           = "OtoparkKayit";
            this.StartPosition  = FormStartPosition.CenterScreen;
            this.Text           = "Otopark Kayıt";
            this.Load          += new EventHandler(this.OtoparkKayit_Load);

            this.grpSahibi.ResumeLayout(false);
            this.grpArac.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void AddLabel(GroupBox grp, string text, int x, int y)
        {
            var lbl = new Label { Text = text, Location = new Point(x, y), AutoSize = true };
            grp.Controls.Add(lbl);
        }

        // Alanlar
        private System.Windows.Forms.GroupBox grpSahibi, grpArac;
        private System.Windows.Forms.Label    lblTC, lblAd, lblSoyad, lblTelefon;
        private System.Windows.Forms.Label    lblPlaka, lblMarka, lblRenk, lblParkYeri;
        private System.Windows.Forms.TextBox  txtTC, txtAd, txtSoyad, txtTelefon, txtPlaka;
        private System.Windows.Forms.ComboBox cmbMarka, cmbRenk, cmbParkYeri;
        private System.Windows.Forms.Button   btnMarkaEkle, btnRenkEkle;
        private System.Windows.Forms.Button   btnKayitOl, btnGuncelle, btnGeri, btnCikis;
    }
}
