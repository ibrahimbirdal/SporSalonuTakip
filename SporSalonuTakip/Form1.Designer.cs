namespace SporSalonuTakip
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
            kullaniciAdiKutusu = new TextBox();
            sifreKutusu = new TextBox();
            uyeSecenegi = new RadioButton();
            antrenorSecenegi = new RadioButton();
            girisYapButonu = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // kullaniciAdiKutusu
            // 
            kullaniciAdiKutusu.Location = new Point(165, 34);
            kullaniciAdiKutusu.Name = "kullaniciAdiKutusu";
            kullaniciAdiKutusu.Size = new Size(125, 27);
            kullaniciAdiKutusu.TabIndex = 0;
            // 
            // sifreKutusu
            // 
            sifreKutusu.Location = new Point(165, 95);
            sifreKutusu.Name = "sifreKutusu";
            sifreKutusu.Size = new Size(125, 27);
            sifreKutusu.TabIndex = 1;
            // 
            // uyeSecenegi
            // 
            uyeSecenegi.AutoSize = true;
            uyeSecenegi.Checked = true;
            uyeSecenegi.Location = new Point(79, 172);
            uyeSecenegi.Name = "uyeSecenegi";
            uyeSecenegi.Size = new Size(55, 24);
            uyeSecenegi.TabIndex = 2;
            uyeSecenegi.TabStop = true;
            uyeSecenegi.Text = "Üye";
            uyeSecenegi.UseVisualStyleBackColor = true;
            // 
            // antrenorSecenegi
            // 
            antrenorSecenegi.AutoSize = true;
            antrenorSecenegi.Location = new Point(221, 172);
            antrenorSecenegi.Name = "antrenorSecenegi";
            antrenorSecenegi.Size = new Size(88, 24);
            antrenorSecenegi.TabIndex = 3;
            antrenorSecenegi.Text = "Antrenör";
            antrenorSecenegi.UseVisualStyleBackColor = true;
            // 
            // girisYapButonu
            // 
            girisYapButonu.Location = new Point(132, 237);
            girisYapButonu.Name = "girisYapButonu";
            girisYapButonu.Size = new Size(94, 29);
            girisYapButonu.TabIndex = 4;
            girisYapButonu.Text = "Giriş Yap";
            girisYapButonu.UseVisualStyleBackColor = true;
            girisYapButonu.Click += girisYapButonu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 34);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 5;
            label1.Text = "kullanıcı adı";
            
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 95);
            label2.Name = "label2";
            label2.Size = new Size(37, 20);
            label2.TabIndex = 6;
            label2.Text = "şifre";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(girisYapButonu);
            Controls.Add(antrenorSecenegi);
            Controls.Add(uyeSecenegi);
            Controls.Add(sifreKutusu);
            Controls.Add(kullaniciAdiKutusu);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox kullaniciAdiKutusu;
        private TextBox sifreKutusu;
        private RadioButton uyeSecenegi;
        private RadioButton antrenorSecenegi;
        private Button girisYapButonu;
        private Label label1;
        private Label label2;
    }
}
