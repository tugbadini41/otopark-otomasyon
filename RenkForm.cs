using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 5: renk ──────────────────────────────────────────────────────
    // Resimde: "Renk" label + TextBox + "Renk Ekle" butonu (tek düğme, basit)
    public partial class RenkForm : Form
    {
        public RenkForm()
        {
            InitializeComponent();
        }

        private void btnRenkEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRenk.Text))
            {
                MessageBox.Show("Renk adı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRenk.Focus();
                return;
            }

            SqlParameter[] prm = { new SqlParameter("@renk", txtRenk.Text.Trim()) };
            DbHelper.ExecuteNonQuery("renk_kayit", prm);
            MessageBox.Show("Renk başarıyla eklendi!", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtRenk.Text = "";
            txtRenk.Focus();
        }

        private void InitializeComponent()
        {
            this.lblRenk     = new System.Windows.Forms.Label();
            this.txtRenk     = new System.Windows.Forms.TextBox();
            this.btnRenkEkle = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ── Renk Label ────────────────────────────────────────────
            this.lblRenk.AutoSize = true;
            this.lblRenk.Location = new Point(60, 120);
            this.lblRenk.Text     = "Renk";

            // ── Renk TextBox ──────────────────────────────────────────
            this.txtRenk.Location = new Point(120, 117);
            this.txtRenk.Size     = new Size(200, 22);
            this.txtRenk.MaxLength = 30;

            // ── Renk Ekle Butonu ──────────────────────────────────────
            this.btnRenkEkle.Location = new Point(120, 165);
            this.btnRenkEkle.Size     = new Size(100, 28);
            this.btnRenkEkle.Text     = "Renk Ekle";
            this.btnRenkEkle.Click   += new EventHandler(this.btnRenkEkle_Click);

            // ── Form ──────────────────────────────────────────────────
            this.BackColor    = SystemColors.Control;
            this.ClientSize   = new Size(420, 320);
            this.Controls.Add(this.lblRenk);
            this.Controls.Add(this.txtRenk);
            this.Controls.Add(this.btnRenkEkle);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox    = false;
            this.Name           = "RenkForm";
            this.StartPosition  = FormStartPosition.CenterParent;
            this.Text           = "renk";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label  lblRenk;
        private System.Windows.Forms.TextBox txtRenk;
        private System.Windows.Forms.Button btnRenkEkle;
    }
}
