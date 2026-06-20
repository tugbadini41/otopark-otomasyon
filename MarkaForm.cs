using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtoparkOtomasyon
{
    // ─── Ekran 6: marka ─────────────────────────────────────────────────────
    // Resimde: "Marka" label + TextBox + "Marka Ekle" butonu (tek düğme, basit)
    public partial class MarkaForm : Form
    {
        public MarkaForm()
        {
            InitializeComponent();
        }

        private void btnMarkaEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text))
            {
                MessageBox.Show("Marka adı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMarka.Focus();
                return;
            }

            SqlParameter[] prm = { new SqlParameter("@marka", txtMarka.Text.Trim()) };
            DbHelper.ExecuteNonQuery("marka_kayit", prm);
            MessageBox.Show("Marka başarıyla eklendi!", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMarka.Text = "";
            txtMarka.Focus();
        }

        private void InitializeComponent()
        {
            this.lblMarka     = new System.Windows.Forms.Label();
            this.txtMarka     = new System.Windows.Forms.TextBox();
            this.btnMarkaEkle = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ── Marka Label ───────────────────────────────────────────
            this.lblMarka.AutoSize = true;
            this.lblMarka.Location = new Point(60, 120);
            this.lblMarka.Text     = "Marka";

            // ── Marka TextBox ─────────────────────────────────────────
            this.txtMarka.Location  = new Point(120, 117);
            this.txtMarka.Size      = new Size(200, 22);
            this.txtMarka.MaxLength = 50;

            // ── Marka Ekle Butonu ─────────────────────────────────────
            this.btnMarkaEkle.Location = new Point(120, 165);
            this.btnMarkaEkle.Size     = new Size(100, 28);
            this.btnMarkaEkle.Text     = "Marka Ekle";
            this.btnMarkaEkle.Click   += new EventHandler(this.btnMarkaEkle_Click);

            // ── Form ──────────────────────────────────────────────────
            this.BackColor    = SystemColors.Control;
            this.ClientSize   = new Size(420, 320);
            this.Controls.Add(this.lblMarka);
            this.Controls.Add(this.txtMarka);
            this.Controls.Add(this.btnMarkaEkle);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox    = false;
            this.Name           = "MarkaForm";
            this.StartPosition  = FormStartPosition.CenterParent;
            this.Text           = "marka";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label   lblMarka;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Button  btnMarkaEkle;
    }
}
