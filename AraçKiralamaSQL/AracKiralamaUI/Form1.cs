using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AracKiralamaUI
{
    public partial class Form1 : Form
    {
        // SQL Server adın farklıysa burayı değiştir (örn: localhost\SQLEXPRESS)
        private readonly string connStr =
            "Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly DataGridView dgv = new DataGridView();
        private readonly ToolStripStatusLabel lblDurum = new ToolStripStatusLabel { Text = "Hazır" };
        private readonly TextBox txtMusteriId = new TextBox { Text = "1", Width = 45 };
        private readonly TextBox txtAracId = new TextBox { Text = "1", Width = 45 };
        private readonly TextBox txtPersonelId = new TextBox { Text = "1", Width = 45 };
        private readonly TextBox txtSubeId = new TextBox { Text = "1", Width = 45 };
        private readonly DateTimePicker dtpBaslangic = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 100 };
        private readonly DateTimePicker dtpBitis = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 100 };

        private const string TemelAracSorgusu = @"
            SELECT
                a.AracID,
                a.Plaka,
                mk.MarkaAdi,
                md.ModelAdi,
                md.VitesTipi,
                md.YakitTipi,
                a.ModelYili,
                a.GunlukUcret,
                a.Durum
            FROM dbo.Araclar AS a
            LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
            LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID";

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            VeriGetir(TemelAracSorgusu + " ORDER BY a.GunlukUcret DESC, a.AracID;", "Tüm Araçlar");
        }

        private void ArayuzuOlustur()
        {
            Text = "Araç Kiralama Yönetim Sistemi (AracKiralama14DB)";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            var pnlUst = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(10, 10, 10, 6),
                BackColor = Color.FromArgb(30, 41, 59),
                WrapContents = false,
                AutoScroll = true
            };

            pnlUst.Controls.Add(ButonYap("Tüm Araçlar", (s, e) =>
                VeriGetir(TemelAracSorgusu + " ORDER BY a.GunlukUcret DESC, a.AracID;", "Tüm Araçlar")));
            pnlUst.Controls.Add(ButonYap("Ekonomik", (s, e) =>
                VeriGetir(TemelAracSorgusu + " WHERE a.GunlukUcret < 3000 ORDER BY a.GunlukUcret ASC;", "Ekonomik Segment"), Color.FromArgb(20, 184, 166)));
            pnlUst.Controls.Add(ButonYap("Orta Segment", (s, e) =>
                VeriGetir(TemelAracSorgusu + " WHERE a.GunlukUcret >= 3000 AND a.GunlukUcret < 5000 ORDER BY a.GunlukUcret ASC;", "Orta Segment"), Color.FromArgb(99, 102, 241)));
            pnlUst.Controls.Add(ButonYap("Lüks Segment", (s, e) =>
                VeriGetir(TemelAracSorgusu + " WHERE a.GunlukUcret >= 5000 ORDER BY a.GunlukUcret DESC;", "Lüks Segment"), Color.FromArgb(217, 70, 239)));
            pnlUst.Controls.Add(ButonYap("Fiyat Özeti", (s, e) =>
                VeriGetir("SELECT * FROM dbo.vw_AracFiyatOzeti;", "Fiyat Özeti"), Color.FromArgb(245, 158, 11)));
            pnlUst.Controls.Add(ButonYap("Aktif Kiralamalar", (s, e) =>
                VeriGetir("SELECT * FROM dbo.vw_AktifKiralamalar;", "Aktif Kiralamalar"), Color.FromArgb(59, 130, 246)));
            pnlUst.Controls.Add(ButonYap("Şube Özeti", (s, e) =>
                VeriGetir("SELECT * FROM dbo.vw_SubeAracOzeti;", "Şube Özeti"), Color.FromArgb(59, 130, 246)));
            pnlUst.Controls.Add(ButonYap("Performans", (s, e) =>
                VeriGetir("SELECT * FROM dbo.vw_AracPerformansOzeti ORDER BY GunlukUcret DESC, AracID;", "Performans"), Color.FromArgb(59, 130, 246)));
            pnlUst.Controls.Add(ButonYap("Durum Logları", (s, e) =>
                VeriGetir("SELECT TOP 30 * FROM dbo.AracDurumLoglari ORDER BY LogID DESC;", "Durum Logları"), Color.FromArgb(71, 85, 105)));

            var pnlAlt = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                Padding = new Padding(12, 13, 12, 8),
                BackColor = Color.White,
                WrapContents = false
            };

            dtpBitis.Value = DateTime.Today.AddDays(2);

            pnlAlt.Controls.Add(new Label { Text = "Müşteri:", AutoSize = true, Margin = new Padding(4, 6, 2, 0) });
            pnlAlt.Controls.Add(txtMusteriId);
            pnlAlt.Controls.Add(new Label { Text = "Araç:", AutoSize = true, Margin = new Padding(10, 6, 2, 0) });
            pnlAlt.Controls.Add(txtAracId);
            pnlAlt.Controls.Add(new Label { Text = "Personel:", AutoSize = true, Margin = new Padding(10, 6, 2, 0) });
            pnlAlt.Controls.Add(txtPersonelId);
            pnlAlt.Controls.Add(new Label { Text = "Şube:", AutoSize = true, Margin = new Padding(10, 6, 2, 0) });
            pnlAlt.Controls.Add(txtSubeId);
            pnlAlt.Controls.Add(new Label { Text = "Başlangıç:", AutoSize = true, Margin = new Padding(10, 6, 2, 0) });
            pnlAlt.Controls.Add(dtpBaslangic);
            pnlAlt.Controls.Add(new Label { Text = "Bitiş:", AutoSize = true, Margin = new Padding(10, 6, 2, 0) });
            pnlAlt.Controls.Add(dtpBitis);

            var btnKirala = ButonYap("Kiralama Oluştur", (s, e) => KiralamaOlustur(), Color.FromArgb(16, 185, 129));
            btnKirala.Margin = new Padding(14, 0, 0, 0);
            pnlAlt.Controls.Add(btnKirala);

            var statusStrip = new StatusStrip { BackColor = Color.FromArgb(226, 232, 240) };
            statusStrip.Items.Add(lblDurum);

            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 32;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.Columns.Contains("AracID"))
                {
                    var val = dgv.Rows[e.RowIndex].Cells["AracID"].Value;
                    if (val != null && val != DBNull.Value)
                        txtAracId.Text = val.ToString();
                }
            };

            Controls.Add(dgv);
            Controls.Add(pnlUst);
            Controls.Add(pnlAlt);
            Controls.Add(statusStrip);
        }

        private static Button ButonYap(string yazi, EventHandler tiklama, Color? renk = null)
        {
            var btn = new Button
            {
                Text = yazi,
                AutoSize = true,
                Height = 31,
                FlatStyle = FlatStyle.Flat,
                BackColor = renk ?? Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                Padding = new Padding(8, 0, 8, 0),
                Margin = new Padding(0, 0, 6, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += tiklama;
            return btn;
        }

        private void VeriGetir(string sql, string gorunumAdi)
        {
            try
            {
                using var conn = new SqlConnection(connStr);
                using var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);

                dgv.DataSource = null;
                dgv.AutoGenerateColumns = true;
                dgv.DataSource = dt;
                FormatlaTablo();

                lblDurum.Text = $"{conn.Database} | {gorunumAdi} | Toplam {dt.Rows.Count} kayıt";
            }
            catch (SqlException ex)
            {
                lblDurum.Text = $"SQL {ex.Number}: {ex.Message}";
                MessageBox.Show($"SQL Hata {ex.Number}:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblDurum.Text = ex.Message;
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatlaTablo()
        {
            string[] paraKolonlari = { "GunlukUcret", "ToplamBakimMaliyeti", "OrtalamaBakimMaliyeti", "OrtalamaUcret", "EnUcuz", "EnPahali" };
            foreach (var kolon in paraKolonlari)
            {
                if (dgv.Columns.Contains(kolon))
                {
                    dgv.Columns[kolon].DefaultCellStyle.Format = "N2";
                    dgv.Columns[kolon].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            if (dgv.Columns.Contains("AracID"))
            {
                dgv.Columns["AracID"].FillWeight = 55;
                dgv.Columns["AracID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns.Contains("ModelYili"))
            {
                dgv.Columns["ModelYili"].FillWeight = 65;
                dgv.Columns["ModelYili"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void KiralamaOlustur()
        {
            if (!int.TryParse(txtMusteriId.Text, out int musteriId) ||
                !int.TryParse(txtAracId.Text, out int aracId) ||
                !int.TryParse(txtPersonelId.Text, out int personelId) ||
                !int.TryParse(txtSubeId.Text, out int subeId))
            {
                MessageBox.Show("ID alanlarına tam sayı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = new SqlConnection(connStr);
                using var cmd = new SqlCommand("dbo.sp_KiralamaOlustur", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@MusteriID", musteriId);
                cmd.Parameters.AddWithValue("@AracID", aracId);
                cmd.Parameters.AddWithValue("@PersonelID", personelId);
                cmd.Parameters.AddWithValue("@AlisSubeID", subeId);
                cmd.Parameters.AddWithValue("@TeslimSubeID", subeId);
                cmd.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.Date);
                cmd.Parameters.AddWithValue("@BitisTarihi", dtpBitis.Value.Date);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    MessageBox.Show(
                        $"Kiralama açıldı! ID: {reader["YeniKiralamaID"]} | Tutar: {reader["HesaplananTutar"]} TL",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                VeriGetir("SELECT * FROM dbo.vw_AracPerformansOzeti ORDER BY GunlukUcret DESC, AracID;", "Performans");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Kural Engeli ({ex.Number}):\n{ex.Message}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}