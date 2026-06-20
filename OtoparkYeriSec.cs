using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 3: ootoparkyeri_sec ──────────────────────────────────────────
    // Resimde:
    //   • Üstte gri DataGridView (tüm araçlar listesi)
    //   • Sol alt  → "Plaka ve Park yeri" grubu: Plaka Ara (ComboBox), Park yeri (TextBox)
    //   • Sağ alt  → "Araç" grubu: Park Yeri (ComboBox + 2 textbox), Park yeri (3 textbox)
    //   • Orta alt → "Otoparktan Ayrıl" kırmızı buton
    //   • Sol köşe → "Geri" mor buton | Sağ köşe → "Çıkış" mor buton
    public partial class OtoparkYeriSec : Form
    {
        public OtoparkYeriSec()
        {
            InitializeComponent();
        }

        private void OtoparkYeriSec_Load(object sender, EventArgs e)
        {
            TumKayitlariListele();
            PlakalariYukle();
        }

        // ── Listeyi yükle ─────────────────────────────────────────────────
        private void TumKayitlariListele()
        {
            DataTable dt = DbHelper.ExecuteProcedure("arac_sahibi_göster");
            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PlakalariYukle()
        {
            DataTable dt = DbHelper.ExecuteProcedure("arac_sahibi_göster");
            cmbPlakaAra.DataSource    = dt;
            cmbPlakaAra.DisplayMember = "plaka_no";
            cmbPlakaAra.ValueMember   = "plaka_no";
            if (cmbPlakaAra.Items.Count > 0) cmbPlakaAra.SelectedIndex = 0;
        }

        // ── Plaka seçilince bilgileri getir ───────────────────────────────
        private void cmbPlakaAra_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPlakaAra.SelectedIndex < 0) return;
            string plaka = cmbPlakaAra.Text;
            SqlParameter[] prm = { new SqlParameter("@plaka_no", plaka) };
            DataTable dt = DbHelper.ExecuteProcedure("arac_sahibi_plaka_secimi", prm);
            if (dt.Rows.Count > 0)
            {
                txtParkYeriSol.Text    = dt.Rows[0]["park_yeri"].ToString();
                cmbAracParkYeri.Text   = dt.Rows[0]["park_yeri"].ToString();
                txtAracTc.Text         = dt.Rows[0]["tc_kimlik"].ToString();
                txtAracAd.Text         = dt.Rows[0]["ad"].ToString() + " " + dt.Rows[0]["soyad"].ToString();
                txtParkYeriSag1.Text   = dt.Rows[0]["park_yeri"].ToString();
                txtParkYeriSag2.Text   = dt.Rows[0]["arac_marka"].ToString();
                txtParkYeriSag3.Text   = dt.Rows[0]["arac_renk"].ToString();
            }
        }

        // ── Otoparktan Ayrıl ──────────────────────────────────────────────
        private void btnOtoparkAyril_Click(object sender, EventArgs e)
        {
            string plaka = cmbPlakaAra.Text;
            if (string.IsNullOrWhiteSpace(plaka))
            {
                MessageBox.Show("Lütfen plaka seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Park yerini bul
            string parkYeri = txtParkYeriSol.Text;

            if (MessageBox.Show($"'{plaka}' plakalı araç otoparktan ayrılsın mı?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Araç sahibini sil
                SqlParameter[] prmSil = { new SqlParameter("@plaka_no", plaka) };
                DbHelper.ExecuteNonQuery("plaka_sil", prmSil);

                // Park yerini BOŞ yap
                if (!string.IsNullOrWhiteSpace(parkYeri))
                {
                    SqlParameter[] prmBos = { new SqlParameter("@park_yeri", parkYeri) };
                    DbHelper.ExecuteNonQuery("aracdurumubos_güncelle", prmBos);
                }

                MessageBox.Show("Araç otoparktan ayrıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TumKayitlariListele();
                PlakalariYukle();
                txtParkYeriSol.Text = txtAracTc.Text = txtAracAd.Text = "";
                cmbAracParkYeri.Text = txtParkYeriSag1.Text = txtParkYeriSag2.Text = txtParkYeriSag3.Text = "";
            }
        }

        // ── Geri / Çıkış ──────────────────────────────────────────────────
        private void btnGeri_Click(object sender, EventArgs e)  { this.Close(); }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // ══════════════════════════════════════════════════════════════════
        //  InitializeComponent — Resim 3 (Ekran 3)'e birebir uygun
        // ══════════════════════════════════════════════════════════════════
        private void InitializeComponent()
        {
            this.dataGridView1     = new System.Windows.Forms.DataGridView();
            this.grpPlaka          = new System.Windows.Forms.GroupBox();
            this.lblPlakaAra       = new System.Windows.Forms.Label();
            this.cmbPlakaAra       = new System.Windows.Forms.ComboBox();
            this.lblParkYeriSol    = new System.Windows.Forms.Label();
            this.txtParkYeriSol    = new System.Windows.Forms.TextBox();
            this.grpArac           = new System.Windows.Forms.GroupBox();
            this.lblAracParkYeri   = new System.Windows.Forms.Label();
            this.cmbAracParkYeri   = new System.Windows.Forms.ComboBox();
            this.txtAracTc         = new System.Windows.Forms.TextBox();
            this.txtAracAd         = new System.Windows.Forms.TextBox();
            this.lblParkYeriSag    = new System.Windows.Forms.Label();
            this.txtParkYeriSag1   = new System.Windows.Forms.TextBox();
            this.txtParkYeriSag2   = new System.Windows.Forms.TextBox();
            this.txtParkYeriSag3   = new System.Windows.Forms.TextBox();
            this.btnOtoparkAyril   = new System.Windows.Forms.Button();
            this.btnGeri           = new System.Windows.Forms.Button();
            this.btnCikis          = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grpPlaka.SuspendLayout();
            this.grpArac.SuspendLayout();
            this.SuspendLayout();

            // ── DataGridView (üst bölüm — gri arka plan) ──────────────
            this.dataGridView1.Location            = new Point(10, 10);
            this.dataGridView1.Size                = new Size(860, 180);
            this.dataGridView1.ReadOnly            = true;
            this.dataGridView1.AllowUserToAddRows  = false;
            this.dataGridView1.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.RowHeadersVisible   = false;
            this.dataGridView1.BackgroundColor     = Color.LightGray;
            this.dataGridView1.BorderStyle         = BorderStyle.FixedSingle;

            // ── grpPlaka (sol alt) ─────────────────────────────────────
            this.grpPlaka.Location = new Point(10, 200);
            this.grpPlaka.Size     = new Size(280, 100);
            this.grpPlaka.Text     = "Plaka ve Park yeri";

            this.lblPlakaAra.Text     = "Plaka Ara"; this.lblPlakaAra.Location = new Point(8, 28); this.lblPlakaAra.AutoSize = true;
            this.cmbPlakaAra.Location = new Point(80, 25); this.cmbPlakaAra.Size = new Size(180, 22); this.cmbPlakaAra.DropDownStyle = ComboBoxStyle.DropDownList; this.cmbPlakaAra.SelectedIndexChanged += new EventHandler(this.cmbPlakaAra_SelectedIndexChanged);

            this.lblParkYeriSol.Text     = "Park yeri"; this.lblParkYeriSol.Location = new Point(8, 60); this.lblParkYeriSol.AutoSize = true;
            this.txtParkYeriSol.Location = new Point(80, 57); this.txtParkYeriSol.Size = new Size(180, 22); this.txtParkYeriSol.ReadOnly = true; this.txtParkYeriSol.BackColor = Color.WhiteSmoke;

            this.grpPlaka.Controls.Add(this.lblPlakaAra);
            this.grpPlaka.Controls.Add(this.cmbPlakaAra);
            this.grpPlaka.Controls.Add(this.lblParkYeriSol);
            this.grpPlaka.Controls.Add(this.txtParkYeriSol);

            // ── grpArac (sağ alt) ──────────────────────────────────────
            this.grpArac.Location = new Point(310, 200);
            this.grpArac.Size     = new Size(560, 100);
            this.grpArac.Text     = "Araç";

            this.lblAracParkYeri.Text     = "Park Yeri"; this.lblAracParkYeri.Location = new Point(8, 28); this.lblAracParkYeri.AutoSize = true;
            this.cmbAracParkYeri.Location = new Point(75, 25); this.cmbAracParkYeri.Size = new Size(120, 22); this.cmbAracParkYeri.DropDownStyle = ComboBoxStyle.DropDownList;
            this.txtAracTc.Location       = new Point(200, 25); this.txtAracTc.Size = new Size(120, 22); this.txtAracTc.ReadOnly = true; this.txtAracTc.BackColor = Color.WhiteSmoke;
            this.txtAracAd.Location       = new Point(325, 25); this.txtAracAd.Size = new Size(220, 22); this.txtAracAd.ReadOnly = true; this.txtAracAd.BackColor = Color.WhiteSmoke;

            this.lblParkYeriSag.Text      = "Park yeri"; this.lblParkYeriSag.Location = new Point(8, 60); this.lblParkYeriSag.AutoSize = true;
            this.txtParkYeriSag1.Location = new Point(75, 57);  this.txtParkYeriSag1.Size = new Size(120, 22); this.txtParkYeriSag1.ReadOnly = true; this.txtParkYeriSag1.BackColor = Color.WhiteSmoke;
            this.txtParkYeriSag2.Location = new Point(200, 57); this.txtParkYeriSag2.Size = new Size(120, 22); this.txtParkYeriSag2.ReadOnly = true; this.txtParkYeriSag2.BackColor = Color.WhiteSmoke;
            this.txtParkYeriSag3.Location = new Point(325, 57); this.txtParkYeriSag3.Size = new Size(120, 22); this.txtParkYeriSag3.ReadOnly = true; this.txtParkYeriSag3.BackColor = Color.WhiteSmoke;

            this.grpArac.Controls.Add(this.lblAracParkYeri);
            this.grpArac.Controls.Add(this.cmbAracParkYeri);
            this.grpArac.Controls.Add(this.txtAracTc);
            this.grpArac.Controls.Add(this.txtAracAd);
            this.grpArac.Controls.Add(this.lblParkYeriSag);
            this.grpArac.Controls.Add(this.txtParkYeriSag1);
            this.grpArac.Controls.Add(this.txtParkYeriSag2);
            this.grpArac.Controls.Add(this.txtParkYeriSag3);

            // ── btnOtoparkAyril — kırmızı, ortada ─────────────────────
            this.btnOtoparkAyril.Location  = new Point(340, 315);
            this.btnOtoparkAyril.Size      = new Size(200, 34);
            this.btnOtoparkAyril.Text      = "Otoparktan Ayrıl";
            this.btnOtoparkAyril.BackColor = Color.Red;
            this.btnOtoparkAyril.ForeColor = Color.White;
            this.btnOtoparkAyril.Font      = new Font("Arial", 11F, FontStyle.Bold);
            this.btnOtoparkAyril.FlatStyle = FlatStyle.Flat;
            this.btnOtoparkAyril.Click    += new EventHandler(this.btnOtoparkAyril_Click);

            // ── Geri + Çıkış — mor ────────────────────────────────────
            Color mor = Color.FromArgb(102, 0, 153);
            this.btnGeri.Location  = new Point(20, 315);  this.btnGeri.Size  = new Size(90, 34); this.btnGeri.Text  = "Geri";  this.btnGeri.BackColor  = mor; this.btnGeri.ForeColor  = Color.White; this.btnGeri.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnGeri.FlatStyle = FlatStyle.Flat; this.btnGeri.Click  += new EventHandler(this.btnGeri_Click);
            this.btnCikis.Location = new Point(750, 315); this.btnCikis.Size = new Size(90, 34); this.btnCikis.Text = "Çıkış"; this.btnCikis.BackColor = mor; this.btnCikis.ForeColor = Color.White; this.btnCikis.Font = new Font("Arial", 11F, FontStyle.Bold); this.btnCikis.FlatStyle = FlatStyle.Flat; this.btnCikis.Click += new EventHandler(this.btnCikis_Click);

            // ── Form ──────────────────────────────────────────────────
            this.BackColor    = SystemColors.Control;
            this.ClientSize   = new Size(880, 365);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.grpPlaka);
            this.Controls.Add(this.grpArac);
            this.Controls.Add(this.btnOtoparkAyril);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox    = false;
            this.Name           = "OtoparkYeriSec";
            this.StartPosition  = FormStartPosition.CenterScreen;
            this.Text           = "ootoparkyeri_sec";
            this.Load          += new EventHandler(this.OtoparkYeriSec_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grpPlaka.ResumeLayout(false);
            this.grpArac.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox     grpPlaka, grpArac;
        private System.Windows.Forms.Label        lblPlakaAra, lblParkYeriSol, lblAracParkYeri, lblParkYeriSag;
        private System.Windows.Forms.ComboBox     cmbPlakaAra, cmbAracParkYeri;
        private System.Windows.Forms.TextBox      txtParkYeriSol, txtAracTc, txtAracAd;
        private System.Windows.Forms.TextBox      txtParkYeriSag1, txtParkYeriSag2, txtParkYeriSag3;
        private System.Windows.Forms.Button       btnOtoparkAyril, btnGeri, btnCikis;
    }
}
