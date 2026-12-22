namespace YurtOtomasyon
{
    partial class FormGider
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
            this.label8 = new System.Windows.Forms.Label();
            this.blokKutusu = new System.Windows.Forms.TextBox();
            this.personelKutusu = new System.Windows.Forms.TextBox();
            this.turKutusu = new System.Windows.Forms.TextBox();
            this.tutarKutusu = new System.Windows.Forms.TextBox();
            this.tarihSecici = new System.Windows.Forms.DateTimePicker();
            this.aciklamaKutusu = new System.Windows.Forms.TextBox();
            this.ekleButonu = new System.Windows.Forms.Button();
            this.guncelleButonu = new System.Windows.Forms.Button();
            this.silButonu = new System.Windows.Forms.Button();
            this.listeKarti = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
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
            this.label1.Size = new System.Drawing.Size(108, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Giderler";
            // 
            // formKarti
            // 
            this.formKarti.BackColor = System.Drawing.Color.White;
            this.formKarti.Controls.Add(this.silButonu);
            this.formKarti.Controls.Add(this.guncelleButonu);
            this.formKarti.Controls.Add(this.ekleButonu);
            this.formKarti.Controls.Add(this.aciklamaKutusu);
            this.formKarti.Controls.Add(this.tarihSecici);
            this.formKarti.Controls.Add(this.tutarKutusu);
            this.formKarti.Controls.Add(this.turKutusu);
            this.formKarti.Controls.Add(this.personelKutusu);
            this.formKarti.Controls.Add(this.blokKutusu);
            this.formKarti.Controls.Add(this.label8);
            this.formKarti.Controls.Add(this.label7);
            this.formKarti.Controls.Add(this.label6);
            this.formKarti.Controls.Add(this.label5);
            this.formKarti.Controls.Add(this.label4);
            this.formKarti.Controls.Add(this.label3);
            this.formKarti.Controls.Add(this.label2);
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
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Gider Bilgileri";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "Blok ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(174, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Personel ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(328, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(28, 17);
            this.label5.TabIndex = 3;
            this.label5.Text = "Tür";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(482, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 17);
            this.label6.TabIndex = 4;
            this.label6.Text = "Tutar";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(636, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 17);
            this.label7.TabIndex = 5;
            this.label7.Text = "Tarih";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(790, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "Açıklama";
            // 
            // blokKutusu
            // 
            this.blokKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.blokKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.blokKutusu.Location = new System.Drawing.Point(20, 92);
            this.blokKutusu.Name = "blokKutusu";
            this.blokKutusu.Size = new System.Drawing.Size(141, 25);
            this.blokKutusu.TabIndex = 7;
            // 
            // personelKutusu
            // 
            this.personelKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.personelKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.personelKutusu.Location = new System.Drawing.Point(174, 92);
            this.personelKutusu.Name = "personelKutusu";
            this.personelKutusu.Size = new System.Drawing.Size(141, 25);
            this.personelKutusu.TabIndex = 8;
            // 
            // turKutusu
            // 
            this.turKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.turKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.turKutusu.Location = new System.Drawing.Point(328, 92);
            this.turKutusu.Name = "turKutusu";
            this.turKutusu.Size = new System.Drawing.Size(141, 25);
            this.turKutusu.TabIndex = 9;
            // 
            // tutarKutusu
            // 
            this.tutarKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tutarKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tutarKutusu.Location = new System.Drawing.Point(482, 92);
            this.tutarKutusu.Name = "tutarKutusu";
            this.tutarKutusu.Size = new System.Drawing.Size(141, 25);
            this.tutarKutusu.TabIndex = 10;
            // 
            // tarihSecici
            // 
            this.tarihSecici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tarihSecici.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tarihSecici.Location = new System.Drawing.Point(636, 92);
            this.tarihSecici.Name = "tarihSecici";
            this.tarihSecici.Size = new System.Drawing.Size(141, 25);
            this.tarihSecici.TabIndex = 11;
            // 
            // aciklamaKutusu
            // 
            this.aciklamaKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.aciklamaKutusu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.aciklamaKutusu.Location = new System.Drawing.Point(790, 92);
            this.aciklamaKutusu.Name = "aciklamaKutusu";
            this.aciklamaKutusu.Size = new System.Drawing.Size(141, 25);
            this.aciklamaKutusu.TabIndex = 12;
            // 
            // ekleButonu
            // 
            this.ekleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.ekleButonu.FlatAppearance.BorderSize = 0;
            this.ekleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ekleButonu.ForeColor = System.Drawing.Color.White;
            this.ekleButonu.Location = new System.Drawing.Point(20, 144);
            this.ekleButonu.Name = "ekleButonu";
            this.ekleButonu.Size = new System.Drawing.Size(150, 40);
            this.ekleButonu.TabIndex = 13;
            this.ekleButonu.Text = "Kayıt Ekle";
            this.ekleButonu.UseVisualStyleBackColor = false;
            // 
            // guncelleButonu
            // 
            this.guncelleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.guncelleButonu.FlatAppearance.BorderSize = 0;
            this.guncelleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.guncelleButonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.guncelleButonu.Location = new System.Drawing.Point(180, 144);
            this.guncelleButonu.Name = "guncelleButonu";
            this.guncelleButonu.Size = new System.Drawing.Size(150, 40);
            this.guncelleButonu.TabIndex = 14;
            this.guncelleButonu.Text = "Güncelle";
            this.guncelleButonu.UseVisualStyleBackColor = false;
            // 
            // silButonu
            // 
            this.silButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.silButonu.FlatAppearance.BorderSize = 0;
            this.silButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.silButonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.silButonu.Location = new System.Drawing.Point(340, 144);
            this.silButonu.Name = "silButonu";
            this.silButonu.Size = new System.Drawing.Size(150, 40);
            this.silButonu.TabIndex = 15;
            this.silButonu.Text = "Sil";
            this.silButonu.UseVisualStyleBackColor = false;
            // 
            // listeKarti
            // 
            this.listeKarti.BackColor = System.Drawing.Color.White;
            this.listeKarti.Controls.Add(this.dataGridView1);
            this.listeKarti.Controls.Add(this.label9);
            this.listeKarti.Location = new System.Drawing.Point(24, 320);
            this.listeKarti.Name = "listeKarti";
            this.listeKarti.Size = new System.Drawing.Size(952, 336);
            this.listeKarti.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label9.Location = new System.Drawing.Point(20, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Gider Listesi";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(920, 256);
            this.dataGridView1.TabIndex = 1;
            // 
            // FormGider
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.listeKarti);
            this.Controls.Add(this.formKarti);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FormGider";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yurt Otomasyonu - Giderler";
            this.Load += new System.EventHandler(this.FormGider_Load);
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
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox blokKutusu;
        private System.Windows.Forms.TextBox personelKutusu;
        private System.Windows.Forms.TextBox turKutusu;
        private System.Windows.Forms.TextBox tutarKutusu;
        private System.Windows.Forms.DateTimePicker tarihSecici;
        private System.Windows.Forms.TextBox aciklamaKutusu;
        private System.Windows.Forms.Button ekleButonu;
        private System.Windows.Forms.Button guncelleButonu;
        private System.Windows.Forms.Button silButonu;
        private System.Windows.Forms.Panel listeKarti;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
