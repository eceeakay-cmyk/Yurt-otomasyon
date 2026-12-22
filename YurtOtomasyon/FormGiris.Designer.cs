namespace YurtOtomasyon
{
    partial class FormGiris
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.kullaniciAdiKutusu = new System.Windows.Forms.TextBox();
            this.sifreKutusu = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.girisButonu = new System.Windows.Forms.Button();
            this.girisKarti = new System.Windows.Forms.Panel();
            this.girisKarti.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(60, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(215, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Yurt Otomasyonu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(22, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Yönetici Girişi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(22, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kullanıcı Adı";
            // 
            // kullaniciAdiKutusu
            // 
            this.kullaniciAdiKutusu.Location = new System.Drawing.Point(25, 72);
            this.kullaniciAdiKutusu.Name = "kullaniciAdiKutusu";
            this.kullaniciAdiKutusu.Size = new System.Drawing.Size(300, 25);
            this.kullaniciAdiKutusu.TabIndex = 3;
            // 
            // sifreKutusu
            // 
            this.sifreKutusu.Location = new System.Drawing.Point(25, 142);
            this.sifreKutusu.Name = "sifreKutusu";
            this.sifreKutusu.Size = new System.Drawing.Size(300, 25);
            this.sifreKutusu.TabIndex = 4;
            this.sifreKutusu.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(22, 122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Şifre";
            // 
            // girisButonu
            // 
            this.girisButonu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.girisButonu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.girisButonu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.girisButonu.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.girisButonu.Location = new System.Drawing.Point(25, 194);
            this.girisButonu.Name = "girisButonu";
            this.girisButonu.Size = new System.Drawing.Size(300, 40);
            this.girisButonu.TabIndex = 6;
            this.girisButonu.Text = "Giriş Yap";
            this.girisButonu.UseVisualStyleBackColor = false;
            this.girisButonu.Click += new System.EventHandler(this.girisButonu_Click);
            // 
            // girisKarti
            // 
            this.girisKarti.BackColor = System.Drawing.Color.White;
            this.girisKarti.Controls.Add(this.label2);
            this.girisKarti.Controls.Add(this.girisButonu);
            this.girisKarti.Controls.Add(this.label3);
            this.girisKarti.Controls.Add(this.sifreKutusu);
            this.girisKarti.Controls.Add(this.label4);
            this.girisKarti.Controls.Add(this.kullaniciAdiKutusu);
            this.girisKarti.Location = new System.Drawing.Point(41, 100);
            this.girisKarti.Name = "girisKarti";
            this.girisKarti.Size = new System.Drawing.Size(432, 280);
            this.girisKarti.TabIndex = 7;
            // 
            // FormGiris
            // 
            this.AcceptButton = this.girisButonu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(558, 457);
            this.Controls.Add(this.girisKarti);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yurt Otomasyonu-Yönetici Girişi";
            this.girisKarti.ResumeLayout(false);
            this.girisKarti.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox kullaniciAdiKutusu;
        private System.Windows.Forms.TextBox sifreKutusu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button girisButonu;
        private System.Windows.Forms.Panel girisKarti;
    }
}