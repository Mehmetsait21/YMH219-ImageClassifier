namespace ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnGorselSec = new Button();
            btnEgit = new Button();
            btnModelYukle = new Button();
            btnToplu = new Button();
            btnKaydet = new Button();
            lblModel = new Label();
            picGoruntu = new PictureBox();
            grpSonuc = new GroupBox();
            lblTahmin = new Label();
            lblGuven = new Label();
            prgGuven = new ProgressBar();
            lblTumSiniflar = new Label();
            lstOlasiliklar = new ListBox();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpSonuc.SuspendLayout();
            grpGecmis.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // btnGorselSec
            btnGorselSec.Location = new Point(12, 12);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(120, 32);
            btnGorselSec.TabIndex = 0;
            btnGorselSec.Text = "Görüntü Seç";
            btnGorselSec.UseVisualStyleBackColor = true;
            // btnEgit
            btnEgit.Location = new Point(138, 12);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(120, 32);
            btnEgit.TabIndex = 1;
            btnEgit.Text = "Modeli Eğit...";
            btnEgit.UseVisualStyleBackColor = true;
            // btnModelYukle
            btnModelYukle.Location = new Point(264, 12);
            btnModelYukle.Name = "btnModelYukle";
            btnModelYukle.Size = new Size(120, 32);
            btnModelYukle.TabIndex = 2;
            btnModelYukle.Text = "Model Yükle...";
            btnModelYukle.UseVisualStyleBackColor = true;
            // btnToplu
            btnToplu.Location = new Point(390, 12);
            btnToplu.Name = "btnToplu";
            btnToplu.Size = new Size(175, 32);
            btnToplu.TabIndex = 3;
            btnToplu.Text = "Klasörü Toplu Tahmin Et";
            btnToplu.UseVisualStyleBackColor = true;
            // btnKaydet
            btnKaydet.Location = new Point(571, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(135, 32);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Sonuçları Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // lblModel
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblModel.ForeColor = Color.Firebrick;
            lblModel.Location = new Point(12, 54);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model: yüklenmedi";
            // picGoruntu
            picGoruntu.BackColor = Color.Black;
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(12, 82);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(520, 420);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            // grpSonuc
            grpSonuc.Controls.Add(lblTahmin);
            grpSonuc.Controls.Add(lblGuven);
            grpSonuc.Controls.Add(prgGuven);
            grpSonuc.Controls.Add(lblTumSiniflar);
            grpSonuc.Controls.Add(lstOlasiliklar);
            grpSonuc.Location = new Point(545, 76);
            grpSonuc.Name = "grpSonuc";
            grpSonuc.Size = new Size(345, 235);
            grpSonuc.TabIndex = 5;
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Tahmin Sonucu";
            // lblTahmin
            lblTahmin.AutoSize = true;
            lblTahmin.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTahmin.Location = new Point(12, 25);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Text = "Tahmin: -";
            // lblGuven
            lblGuven.AutoSize = true;
            lblGuven.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGuven.ForeColor = Color.DimGray;
            lblGuven.Location = new Point(12, 65);
            lblGuven.Name = "lblGuven";
            lblGuven.Text = "Güven: -";
            // prgGuven
            prgGuven.Location = new Point(12, 92);
            prgGuven.Name = "prgGuven";
            prgGuven.Size = new Size(320, 20);
            prgGuven.TabIndex = 0;
            // lblTumSiniflar
            lblTumSiniflar.AutoSize = true;
            lblTumSiniflar.Location = new Point(12, 120);
            lblTumSiniflar.Name = "lblTumSiniflar";
            lblTumSiniflar.Text = "Tüm sınıfların olasılıkları:";
            // lstOlasiliklar
            lstOlasiliklar.Font = new Font("Consolas", 10F);
            lstOlasiliklar.IntegralHeight = false;
            lstOlasiliklar.Location = new Point(12, 140);
            lstOlasiliklar.Name = "lstOlasiliklar";
            lstOlasiliklar.Size = new Size(320, 85);
            lstOlasiliklar.TabIndex = 1;
            // grpGecmis
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Location = new Point(545, 317);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(345, 185);
            grpGecmis.TabIndex = 6;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "İşlem Geçmişi / Toplu Sonuçlar";
            // lstGecmis
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.IntegralHeight = false;
            lstGecmis.Location = new Point(12, 22);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(320, 152);
            lstGecmis.TabIndex = 0;
            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 518);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(902, 22);
            // lblDurum
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 540);
            Controls.Add(btnGorselSec);
            Controls.Add(btnEgit);
            Controls.Add(btnModelYukle);
            Controls.Add(btnToplu);
            Controls.Add(btnKaydet);
            Controls.Add(lblModel);
            Controls.Add(picGoruntu);
            Controls.Add(grpSonuc);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ML.NET Görüntü Sınıflandırıcı";
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            grpGecmis.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGorselSec;
        private Button btnEgit;
        private Button btnModelYukle;
        private Button btnToplu;
        private Button btnKaydet;
        private Label lblModel;
        private PictureBox picGoruntu;
        private GroupBox grpSonuc;
        private Label lblTahmin;
        private Label lblGuven;
        private ProgressBar prgGuven;
        private Label lblTumSiniflar;
        private ListBox lstOlasiliklar;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}