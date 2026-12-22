namespace YurtOtomasyon
{
    partial class FormGirisCikis
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.formKarti = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.ogrenciKutusu = new System.Windows.Forms.TextBox();
            this.tarihSecici = new System.Windows.Forms.DateTimePicker();
            this.turKutusu = new System.Windows.Forms.ComboBox();
            this.saatSecici = new System.Windows.Forms.DateTimePicker();
            this.aciklamaKutusu = new System.Windows.Forms.TextBox();
            this.ekleButonu = new System.Windows.Forms.Button();
            this.guncelleButonu = new System.Windows.Forms.Button();
            this.silButonu = new System.Windows.Forms.Button();
            this.listeKarti = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.formKarti.SuspendLayout();
            this.listeKarti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label1.Location = new System.Drawing.Point(24, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Giriş-Çıkış";
            // 
            // formKarti
            // 
            this.formKarti.BackColor = System.Drawing.Color.White;
            this.formKarti.Controls.Add(this.silButonu);
            this.formKarti.Controls.Add(this.guncelleButonu);
            this.formKarti.Controls.Add(this.ekleButonu);
            this.formKarti.Controls.Add(this.aciklamaKutusu);
            this.formKarti.Controls.Add(this.saatSecici);
            this.formKarti.Controls.Add(this.turKutusu);
            this.formKarti.Controls.Add(this.tarihSecici);
            this.formKarti.Controls.Add(this.ogrenciKutusu);
            this.formKarti.Controls.Add(this.label7);
            this.formKarti.Controls.Add(this.label6);
            this.formKarti.Controls.Add(this.label5);
            this.formKarti.Controls.Add(this.label4);
            this.formKarti.Controls.Add(this.label3);
            this.formKarti.Controls.Add(this.label2);
            this.formKarti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.formKarti.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.formKarti.Location = new System.Drawing.Point(24, 96);
            this.formKarti.Name = "formKarti";
            this.formKarti.Size = new System.Drawing.Size(952, 208);
            this.formKarti.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label2.Location = new System.Drawing.Point(23, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Giriş-Çıkış Bilgileri";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "Öğrenci ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(205, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tarih";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(390, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(28, 17);
            this.label5.TabIndex = 3;
            this.label5.Text = "Tür";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(575, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 17);
            this.label6.TabIndex = 4;
            this.label6.Text = "Saat";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(760, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 17);
            this.label7.TabIndex = 5;
            this.label7.Text = "Açıklama";
            // 
            // ogrenciKutusu
            // 
            this.ogrenciKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ogrenciKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ogrenciKutusu.Location = new System.Drawing.Point(20, 92);
            this.ogrenciKutusu.Name = "ogrenciKutusu";
            this.ogrenciKutusu.Size = new System.Drawing.Size(171, 25);
            this.ogrenciKutusu.TabIndex = 6;
            // 
            // tarihSecici
            // 
            this.tarihSecici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tarihSecici.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tarihSecici.Location = new System.Drawing.Point(205, 92);
            this.tarihSecici.Name = "tarihSecici";
            this.tarihSecici.Size = new System.Drawing.Size(161, 25);
            this.tarihSecici.TabIndex = 7;
            // 
            // turKutusu
            // 
            this.turKutusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.turKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.turKutusu.FormattingEnabled = true;
            this.turKutusu.Location = new System.Drawing.Point(390, 92);
            this.turKutusu.Name = "turKutusu";
            this.turKutusu.Size = new System.Drawing.Size(171, 25);
            this.turKutusu.TabIndex = 8;
            // 
            // saatSecici
            // 
            this.saatSecici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.saatSecici.Location = new System.Drawing.Point(575, 92);
            this.saatSecici.Name = "saatSecici";
            this.saatSecici.Size = new System.Drawing.Size(171, 25);
            this.saatSecici.TabIndex = 9;
            // 
            // aciklamaKutusu
            // 
            this.aciklamaKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.aciklamaKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.aciklamaKutusu.Location = new System.Drawing.Point(760, 92);
            this.aciklamaKutusu.Name = "aciklamaKutusu";
            this.aciklamaKutusu.Size = new System.Drawing.Size(171, 25);
            this.aciklamaKutusu.TabIndex = 10;
            // 
            // ekleButonu
            // 
            this.ekleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ekleButonu.FlatAppearance.BorderSize = 0;
            this.ekleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ekleButonu.ForeColor = System.Drawing.Color.DarkOrange;
            this.ekleButonu.Location = new System.Drawing.Point(20, 144);
            this.ekleButonu.Name = "ekleButonu";
            this.ekleButonu.Size = new System.Drawing.Size(150, 40);
            this.ekleButonu.TabIndex = 11;
            this.ekleButonu.Text = "Kayıt Ekle";
            this.ekleButonu.UseVisualStyleBackColor = false;
            // 
            // guncelleButonu
            // 
            this.guncelleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.guncelleButonu.FlatAppearance.BorderSize = 0;
            this.guncelleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.guncelleButonu.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.guncelleButonu.Location = new System.Drawing.Point(180, 144);
            this.guncelleButonu.Name = "guncelleButonu";
            this.guncelleButonu.Size = new System.Drawing.Size(150, 40);
            this.guncelleButonu.TabIndex = 12;
            this.guncelleButonu.Text = "Güncelle";
            this.guncelleButonu.UseVisualStyleBackColor = false;
            // 
            // silButonu
            // 
            this.silButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.silButonu.FlatAppearance.BorderSize = 0;
            this.silButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.silButonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.silButonu.Location = new System.Drawing.Point(340, 144);
            this.silButonu.Name = "silButonu";
            this.silButonu.Size = new System.Drawing.Size(150, 40);
            this.silButonu.TabIndex = 13;
            this.silButonu.Text = "Sil";
            this.silButonu.UseVisualStyleBackColor = false;
            // 
            // listeKarti
            // 
            this.listeKarti.Controls.Add(this.dataGridView1);
            this.listeKarti.Controls.Add(this.label8);
            this.listeKarti.Location = new System.Drawing.Point(24, 320);
            this.listeKarti.Name = "listeKarti";
            this.listeKarti.Size = new System.Drawing.Size(952, 336);
            this.listeKarti.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label8.Location = new System.Drawing.Point(20, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(127, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Giriş-Çıkış Listesi";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(920, 256);
            this.dataGridView1.TabIndex = 1;
            // 
            // FormGirisCikis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(999, 686);
            this.Controls.Add(this.listeKarti);
            this.Controls.Add(this.formKarti);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FormGirisCikis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yurt Otomasyonu - Giriş Çıkış";
            this.Load += new System.EventHandler(this.FormGirisCikis_Load);
            this.formKarti.ResumeLayout(false);
            this.formKarti.PerformLayout();
            this.listeKarti.ResumeLayout(false);
            this.listeKarti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel formKarti;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker tarihSecici;
        private System.Windows.Forms.TextBox ogrenciKutusu;
        private System.Windows.Forms.TextBox aciklamaKutusu;
        private System.Windows.Forms.DateTimePicker saatSecici;
        private System.Windows.Forms.ComboBox turKutusu;
        private System.Windows.Forms.Button silButonu;
        private System.Windows.Forms.Button guncelleButonu;
        private System.Windows.Forms.Button ekleButonu;
        private System.Windows.Forms.Panel listeKarti;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label8;
    }
}