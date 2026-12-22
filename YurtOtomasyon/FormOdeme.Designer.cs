namespace YurtOtomasyon
{
    partial class FormOdeme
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ogrenciKutusu = new System.Windows.Forms.TextBox();
            this.tarihSecici = new System.Windows.Forms.DateTimePicker();
            this.durumKutusu = new System.Windows.Forms.ComboBox();
            this.ekleButonu = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tutarKutusu = new System.Windows.Forms.TextBox();
            this.donemKutusu = new System.Windows.Forms.TextBox();
            this.guncelleButonu = new System.Windows.Forms.Button();
            this.silButonu = new System.Windows.Forms.Button();
            this.baslikEtiketi = new System.Windows.Forms.Label();
            this.formKarti = new System.Windows.Forms.Panel();
            this.formBasligi = new System.Windows.Forms.Label();
            this.listeKarti = new System.Windows.Forms.Panel();
            this.listeBasligi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.formKarti.SuspendLayout();
            this.listeKarti.SuspendLayout();
            this.SuspendLayout();
            // 
            // ogrenciKutusu
            // 
            this.ogrenciKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ogrenciKutusu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ogrenciKutusu.Location = new System.Drawing.Point(20, 92);
            this.ogrenciKutusu.Name = "ogrenciKutusu";
            this.ogrenciKutusu.Size = new System.Drawing.Size(171, 25);
            this.ogrenciKutusu.TabIndex = 3;
            // 
            // tarihSecici
            // 
            this.tarihSecici.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tarihSecici.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tarihSecici.Location = new System.Drawing.Point(575, 92);
            this.tarihSecici.Name = "tarihSecici";
            this.tarihSecici.Size = new System.Drawing.Size(171, 25);
            this.tarihSecici.TabIndex = 9;
            // 
            // durumKutusu
            // 
            this.durumKutusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.durumKutusu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.durumKutusu.FormattingEnabled = true;
            this.durumKutusu.Location = new System.Drawing.Point(760, 92);
            this.durumKutusu.Name = "durumKutusu";
            this.durumKutusu.Size = new System.Drawing.Size(171, 25);
            this.durumKutusu.TabIndex = 11;
            // 
            // ekleButonu
            // 
            this.ekleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.ekleButonu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ekleButonu.FlatAppearance.BorderSize = 0;
            this.ekleButonu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.ekleButonu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.ekleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ekleButonu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.ekleButonu.ForeColor = System.Drawing.Color.White;
            this.ekleButonu.Location = new System.Drawing.Point(20, 144);
            this.ekleButonu.Name = "ekleButonu";
            this.ekleButonu.Size = new System.Drawing.Size(150, 40);
            this.ekleButonu.TabIndex = 12;
            this.ekleButonu.Text = "Ödeme Ekle";
            this.ekleButonu.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 36;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridView1.Location = new System.Drawing.Point(16, 64);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(920, 256);
            this.dataGridView1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label1.Location = new System.Drawing.Point(20, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Öğrenci ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label2.Location = new System.Drawing.Point(205, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tutar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label3.Location = new System.Drawing.Point(390, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Dönem";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label4.Location = new System.Drawing.Point(575, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Ödeme Tarihi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label5.Location = new System.Drawing.Point(760, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 15);
            this.label5.TabIndex = 10;
            this.label5.Text = "Durum";
            // 
            // tutarKutusu
            // 
            this.tutarKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tutarKutusu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tutarKutusu.Location = new System.Drawing.Point(205, 92);
            this.tutarKutusu.Name = "tutarKutusu";
            this.tutarKutusu.Size = new System.Drawing.Size(171, 25);
            this.tutarKutusu.TabIndex = 5;
            // 
            // donemKutusu
            // 
            this.donemKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.donemKutusu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.donemKutusu.Location = new System.Drawing.Point(390, 92);
            this.donemKutusu.Name = "donemKutusu";
            this.donemKutusu.Size = new System.Drawing.Size(171, 25);
            this.donemKutusu.TabIndex = 7;
            // 
            // guncelleButonu
            // 
            this.guncelleButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.guncelleButonu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guncelleButonu.FlatAppearance.BorderSize = 0;
            this.guncelleButonu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.guncelleButonu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.guncelleButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.guncelleButonu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.guncelleButonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.guncelleButonu.Location = new System.Drawing.Point(180, 144);
            this.guncelleButonu.Name = "guncelleButonu";
            this.guncelleButonu.Size = new System.Drawing.Size(150, 40);
            this.guncelleButonu.TabIndex = 13;
            this.guncelleButonu.Text = "Güncelle";
            this.guncelleButonu.UseVisualStyleBackColor = false;
            // 
            // silButonu
            // 
            this.silButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.silButonu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.silButonu.FlatAppearance.BorderSize = 0;
            this.silButonu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.silButonu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.silButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.silButonu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.silButonu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.silButonu.Location = new System.Drawing.Point(340, 144);
            this.silButonu.Name = "silButonu";
            this.silButonu.Size = new System.Drawing.Size(150, 40);
            this.silButonu.TabIndex = 14;
            this.silButonu.Text = "Sil";
            this.silButonu.UseVisualStyleBackColor = false;
            // 
            // baslikEtiketi
            // 
            this.baslikEtiketi.AutoSize = true;
            this.baslikEtiketi.BackColor = System.Drawing.Color.Transparent;
            this.baslikEtiketi.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.baslikEtiketi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.baslikEtiketi.Location = new System.Drawing.Point(24, 16);
            this.baslikEtiketi.Name = "baslikEtiketi";
            this.baslikEtiketi.Size = new System.Drawing.Size(143, 37);
            this.baslikEtiketi.TabIndex = 30;
            this.baslikEtiketi.Text = "Ödemeler";
            // 
            // formKarti
            // 
            this.formKarti.BackColor = System.Drawing.Color.White;
            this.formKarti.Controls.Add(this.formBasligi);
            this.formKarti.Controls.Add(this.label1);
            this.formKarti.Controls.Add(this.ogrenciKutusu);
            this.formKarti.Controls.Add(this.label2);
            this.formKarti.Controls.Add(this.tutarKutusu);
            this.formKarti.Controls.Add(this.label3);
            this.formKarti.Controls.Add(this.donemKutusu);
            this.formKarti.Controls.Add(this.label4);
            this.formKarti.Controls.Add(this.tarihSecici);
            this.formKarti.Controls.Add(this.label5);
            this.formKarti.Controls.Add(this.durumKutusu);
            this.formKarti.Controls.Add(this.ekleButonu);
            this.formKarti.Controls.Add(this.guncelleButonu);
            this.formKarti.Controls.Add(this.silButonu);
            this.formKarti.Location = new System.Drawing.Point(24, 96);
            this.formKarti.Name = "formKarti";
            this.formKarti.Size = new System.Drawing.Size(952, 208);
            this.formKarti.TabIndex = 2;
            // 
            // formBasligi
            // 
            this.formBasligi.AutoSize = true;
            this.formBasligi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.formBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.formBasligi.Location = new System.Drawing.Point(20, 16);
            this.formBasligi.Name = "formBasligi";
            this.formBasligi.Size = new System.Drawing.Size(116, 20);
            this.formBasligi.TabIndex = 0;
            this.formBasligi.Text = "Ödeme Bilgileri";
            // 
            // listeKarti
            // 
            this.listeKarti.BackColor = System.Drawing.Color.White;
            this.listeKarti.Controls.Add(this.listeBasligi);
            this.listeKarti.Controls.Add(this.dataGridView1);
            this.listeKarti.Location = new System.Drawing.Point(24, 320);
            this.listeKarti.Name = "listeKarti";
            this.listeKarti.Size = new System.Drawing.Size(952, 336);
            this.listeKarti.TabIndex = 3;
            // 
            // listeBasligi
            // 
            this.listeBasligi.AutoSize = true;
            this.listeBasligi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.listeBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.listeBasligi.Location = new System.Drawing.Point(20, 16);
            this.listeBasligi.Name = "listeBasligi";
            this.listeBasligi.Size = new System.Drawing.Size(107, 20);
            this.listeBasligi.TabIndex = 0;
            this.listeBasligi.Text = "Ödeme Listesi";
            // 
            // FormOdeme
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.formKarti);
            this.Controls.Add(this.listeKarti);
            this.Controls.Add(this.baslikEtiketi);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormOdeme";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yurt Otomasyonu — Ödemeler";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.formKarti.ResumeLayout(false);
            this.formKarti.PerformLayout();
            this.listeKarti.ResumeLayout(false);
            this.listeKarti.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ogrenciKutusu;
        private System.Windows.Forms.DateTimePicker tarihSecici;
        private System.Windows.Forms.ComboBox durumKutusu;
        private System.Windows.Forms.Button ekleButonu;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tutarKutusu;
        private System.Windows.Forms.TextBox donemKutusu;
        private System.Windows.Forms.Button guncelleButonu;
        private System.Windows.Forms.Button silButonu;
        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.Panel formKarti;
        private System.Windows.Forms.Label formBasligi;
        private System.Windows.Forms.Panel listeKarti;
        private System.Windows.Forms.Label listeBasligi;
    }
}
