namespace YuzTanima
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnGoruntuSec = new Button();
            btnYuzAlgila = new Button();
            lblDurum = new Label();
            lblTahmin = new Label();
            lblSkor = new Label();
            btnKisiEkle = new Button();
            lblKisiAdi = new Label();
            txtKisiAdi = new TextBox();
            lblKayitDurum = new Label();
            pnlKontroller = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlKontroller.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(15, 23, 42);
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(30, 110);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(650, 540);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnKameraBaslat
            // 
            btnKameraBaslat.BackColor = Color.FromArgb(22, 163, 74);
            btnKameraBaslat.Cursor = Cursors.Hand;
            btnKameraBaslat.FlatAppearance.BorderSize = 0;
            btnKameraBaslat.FlatStyle = FlatStyle.Flat;
            btnKameraBaslat.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKameraBaslat.ForeColor = Color.White;
            btnKameraBaslat.Location = new Point(20, 20);
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(310, 42);
            btnKameraBaslat.TabIndex = 1;
            btnKameraBaslat.Text = "Kamera Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = false;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            // 
            // btnKameraDurdur
            // 
            btnKameraDurdur.BackColor = Color.FromArgb(220, 38, 38);
            btnKameraDurdur.Cursor = Cursors.Hand;
            btnKameraDurdur.FlatAppearance.BorderSize = 0;
            btnKameraDurdur.FlatStyle = FlatStyle.Flat;
            btnKameraDurdur.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKameraDurdur.ForeColor = Color.White;
            btnKameraDurdur.Location = new Point(20, 72);
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(310, 42);
            btnKameraDurdur.TabIndex = 2;
            btnKameraDurdur.Text = "Kamera Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = false;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            // 
            // btnGoruntuSec
            // 
            btnGoruntuSec.BackColor = Color.FromArgb(37, 99, 235);
            btnGoruntuSec.Cursor = Cursors.Hand;
            btnGoruntuSec.FlatAppearance.BorderSize = 0;
            btnGoruntuSec.FlatStyle = FlatStyle.Flat;
            btnGoruntuSec.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGoruntuSec.ForeColor = Color.White;
            btnGoruntuSec.Location = new Point(20, 124);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(310, 42);
            btnGoruntuSec.TabIndex = 3;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = false;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            // 
            // btnYuzAlgila
            // 
            btnYuzAlgila.BackColor = Color.FromArgb(124, 58, 237);
            btnYuzAlgila.Cursor = Cursors.Hand;
            btnYuzAlgila.FlatAppearance.BorderSize = 0;
            btnYuzAlgila.FlatStyle = FlatStyle.Flat;
            btnYuzAlgila.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYuzAlgila.ForeColor = Color.White;
            btnYuzAlgila.Location = new Point(20, 176);
            btnYuzAlgila.Name = "btnYuzAlgila";
            btnYuzAlgila.Size = new Size(310, 42);
            btnYuzAlgila.TabIndex = 4;
            btnYuzAlgila.Text = "Yüz Algıla";
            btnYuzAlgila.UseVisualStyleBackColor = false;
            btnYuzAlgila.Click += btnYuzAlgila_Click;
            // 
            // lblDurum
            // 
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.FromArgb(22, 163, 74);
            lblDurum.Location = new Point(20, 235);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(310, 30);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Durum: Bekleniyor";
            // 
            // lblTahmin
            // 
            lblTahmin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTahmin.ForeColor = Color.FromArgb(30, 64, 175);
            lblTahmin.Location = new Point(20, 275);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(310, 45);
            lblTahmin.TabIndex = 6;
            lblTahmin.Text = "Tanınan kişi: -";
            // 
            // lblSkor
            // 
            lblSkor.ForeColor = Color.FromArgb(71, 85, 105);
            lblSkor.Location = new Point(20, 325);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(310, 30);
            lblSkor.TabIndex = 7;
            lblSkor.Text = "Benzerlik: -";
            // 
            // btnKisiEkle
            // 
            btnKisiEkle.BackColor = Color.FromArgb(8, 145, 178);
            btnKisiEkle.Cursor = Cursors.Hand;
            btnKisiEkle.FlatAppearance.BorderSize = 0;
            btnKisiEkle.FlatStyle = FlatStyle.Flat;
            btnKisiEkle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKisiEkle.ForeColor = Color.White;
            btnKisiEkle.Location = new Point(20, 450);
            btnKisiEkle.Name = "btnKisiEkle";
            btnKisiEkle.Size = new Size(310, 42);
            btnKisiEkle.TabIndex = 8;
            btnKisiEkle.Text = "Kişiyi Kaydet";
            btnKisiEkle.UseVisualStyleBackColor = false;
            btnKisiEkle.Click += btnKisiEkle_Click;
            // 
            // lblKisiAdi
            // 
            lblKisiAdi.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKisiAdi.Location = new Point(20, 375);
            lblKisiAdi.Name = "lblKisiAdi";
            lblKisiAdi.Size = new Size(310, 25);
            lblKisiAdi.TabIndex = 9;
            lblKisiAdi.Text = "Yeni kişi adı:";
            // 
            // txtKisiAdi
            // 
            txtKisiAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKisiAdi.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtKisiAdi.Location = new Point(20, 405);
            txtKisiAdi.Name = "txtKisiAdi";
            txtKisiAdi.Size = new Size(310, 27);
            txtKisiAdi.TabIndex = 10;
            // 
            // lblKayitDurum
            // 
            lblKayitDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKayitDurum.ForeColor = Color.FromArgb(22, 163, 74);
            lblKayitDurum.Location = new Point(20, 500);
            lblKayitDurum.Name = "lblKayitDurum";
            lblKayitDurum.Size = new Size(310, 30);
            lblKayitDurum.TabIndex = 11;
            lblKayitDurum.Text = "Kayıt bekleniyor";
            // 
            // pnlKontroller
            // 
            pnlKontroller.BackColor = Color.White;
            pnlKontroller.Controls.Add(btnKameraBaslat);
            pnlKontroller.Controls.Add(btnKameraDurdur);
            pnlKontroller.Controls.Add(btnGoruntuSec);
            pnlKontroller.Controls.Add(btnYuzAlgila);
            pnlKontroller.Controls.Add(lblDurum);
            pnlKontroller.Controls.Add(lblTahmin);
            pnlKontroller.Controls.Add(lblSkor);
            pnlKontroller.Controls.Add(lblKisiAdi);
            pnlKontroller.Controls.Add(txtKisiAdi);
            pnlKontroller.Controls.Add(btnKisiEkle);
            pnlKontroller.Controls.Add(lblKayitDurum);
            pnlKontroller.Location = new Point(710, 110);
            pnlKontroller.Name = "pnlKontroller";
            pnlKontroller.Padding = new Padding(15);
            pnlKontroller.Size = new Size(350, 540);
            pnlKontroller.TabIndex = 14;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(30, 64, 175);
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(600, 40);
            lblBaslik.TabIndex = 12;
            lblBaslik.Text = "Yusuf HEX Yüz Tanıma Sistemi";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.Location = new Point(33, 62);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(600, 25);
            lblAltBaslik.TabIndex = 13;
            lblAltBaslik.Text = "OpenCV ile yüz algılama ve tanıma uygulaması";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1104, 721);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(pnlKontroller);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            MinimumSize = new Size(1120, 760);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Yüz Tanıma Sistemi";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlKontroller.ResumeLayout(false);
            pnlKontroller.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnGoruntuSec;
        private Button btnYuzAlgila;
        private Label lblDurum;
        private Label lblTahmin;
        private Label lblSkor;
        private Button btnKisiEkle;
        private Label lblKisiAdi;
        private TextBox txtKisiAdi;
        private Label lblKayitDurum;
        private Panel pnlKontroller;
        private Label lblBaslik;
        private Label lblAltBaslik;
    }
}