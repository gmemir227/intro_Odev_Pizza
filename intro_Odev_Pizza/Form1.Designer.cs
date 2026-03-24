namespace intro_Odev_Pizza
{
    partial class Form1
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
            this.cmbBoyut = new System.Windows.Forms.ComboBox();
            this.chkSalam = new System.Windows.Forms.CheckBox();
            this.chkSosis = new System.Windows.Forms.CheckBox();
            this.chkPeynir = new System.Windows.Forms.CheckBox();
            this.chkMisir = new System.Windows.Forms.CheckBox();
            this.chkZeytin = new System.Windows.Forms.CheckBox();
            this.chkMantar = new System.Windows.Forms.CheckBox();
            this.groupBoxPizzalar = new System.Windows.Forms.GroupBox();
            this.rbTurkish = new System.Windows.Forms.RadioButton();
            this.rbAmerikan = new System.Windows.Forms.RadioButton();
            this.rbHawaii = new System.Windows.Forms.RadioButton();
            this.rbIspanyol = new System.Windows.Forms.RadioButton();
            this.rbAlman = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lstSiparisler = new System.Windows.Forms.ListBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblGenelToplam = new System.Windows.Forms.Label();
            this.groupBoxMalzemeler = new System.Windows.Forms.GroupBox();
            this.groupBoxPizzalar.SuspendLayout();
            this.groupBoxMalzemeler.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pizza Boyutu :";
            // 
            // cmbBoyut
            // 
            this.cmbBoyut.FormattingEnabled = true;
            this.cmbBoyut.Items.AddRange(new object[] {
            "İnce (10 TL)",
            "Ekstra İnce (15 TL)",
            "Orta (20 TL)",
            "Kalın (30 TL)",
            "Ekstra Kalın (40 TL)"});
            this.cmbBoyut.Location = new System.Drawing.Point(109, 43);
            this.cmbBoyut.Name = "cmbBoyut";
            this.cmbBoyut.Size = new System.Drawing.Size(187, 24);
            this.cmbBoyut.TabIndex = 1;
            // 
            // chkSalam
            // 
            this.chkSalam.AutoSize = true;
            this.chkSalam.BackColor = System.Drawing.SystemColors.Control;
            this.chkSalam.Location = new System.Drawing.Point(6, 21);
            this.chkSalam.Name = "chkSalam";
            this.chkSalam.Size = new System.Drawing.Size(68, 20);
            this.chkSalam.TabIndex = 2;
            this.chkSalam.Text = "Salam";
            this.chkSalam.UseVisualStyleBackColor = false;
            // 
            // chkSosis
            // 
            this.chkSosis.AutoSize = true;
            this.chkSosis.BackColor = System.Drawing.SystemColors.Control;
            this.chkSosis.Location = new System.Drawing.Point(6, 47);
            this.chkSosis.Name = "chkSosis";
            this.chkSosis.Size = new System.Drawing.Size(63, 20);
            this.chkSosis.TabIndex = 4;
            this.chkSosis.Text = "Sosis";
            this.chkSosis.UseVisualStyleBackColor = false;
            // 
            // chkPeynir
            // 
            this.chkPeynir.AutoSize = true;
            this.chkPeynir.BackColor = System.Drawing.SystemColors.Control;
            this.chkPeynir.Location = new System.Drawing.Point(6, 73);
            this.chkPeynir.Name = "chkPeynir";
            this.chkPeynir.Size = new System.Drawing.Size(108, 20);
            this.chkPeynir.TabIndex = 5;
            this.chkPeynir.Text = "Ekstra Peynir";
            this.chkPeynir.UseVisualStyleBackColor = false;
            // 
            // chkMisir
            // 
            this.chkMisir.AutoSize = true;
            this.chkMisir.BackColor = System.Drawing.SystemColors.Control;
            this.chkMisir.Location = new System.Drawing.Point(6, 99);
            this.chkMisir.Name = "chkMisir";
            this.chkMisir.Size = new System.Drawing.Size(57, 20);
            this.chkMisir.TabIndex = 6;
            this.chkMisir.Text = "Mısır";
            this.chkMisir.UseVisualStyleBackColor = false;
            // 
            // chkZeytin
            // 
            this.chkZeytin.AutoSize = true;
            this.chkZeytin.BackColor = System.Drawing.SystemColors.Control;
            this.chkZeytin.Location = new System.Drawing.Point(6, 125);
            this.chkZeytin.Name = "chkZeytin";
            this.chkZeytin.Size = new System.Drawing.Size(65, 20);
            this.chkZeytin.TabIndex = 7;
            this.chkZeytin.Text = "Zeytin";
            this.chkZeytin.UseVisualStyleBackColor = false;
            // 
            // chkMantar
            // 
            this.chkMantar.AutoSize = true;
            this.chkMantar.BackColor = System.Drawing.SystemColors.Control;
            this.chkMantar.Location = new System.Drawing.Point(6, 151);
            this.chkMantar.Name = "chkMantar";
            this.chkMantar.Size = new System.Drawing.Size(70, 20);
            this.chkMantar.TabIndex = 8;
            this.chkMantar.Text = "Mantar";
            this.chkMantar.UseVisualStyleBackColor = false;
            // 
            // groupBoxPizzalar
            // 
            this.groupBoxPizzalar.Controls.Add(this.rbAlman);
            this.groupBoxPizzalar.Controls.Add(this.rbHawaii);
            this.groupBoxPizzalar.Controls.Add(this.rbIspanyol);
            this.groupBoxPizzalar.Controls.Add(this.rbAmerikan);
            this.groupBoxPizzalar.Controls.Add(this.rbTurkish);
            this.groupBoxPizzalar.Location = new System.Drawing.Point(311, 57);
            this.groupBoxPizzalar.Name = "groupBoxPizzalar";
            this.groupBoxPizzalar.Size = new System.Drawing.Size(210, 203);
            this.groupBoxPizzalar.TabIndex = 9;
            this.groupBoxPizzalar.TabStop = false;
            this.groupBoxPizzalar.Text = "Pizza Çeşidi";
            // 
            // rbTurkish
            // 
            this.rbTurkish.AutoSize = true;
            this.rbTurkish.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbTurkish.Location = new System.Drawing.Point(18, 21);
            this.rbTurkish.Name = "rbTurkish";
            this.rbTurkish.Size = new System.Drawing.Size(98, 29);
            this.rbTurkish.TabIndex = 0;
            this.rbTurkish.TabStop = true;
            this.rbTurkish.Text = "Turkish";
            this.rbTurkish.UseVisualStyleBackColor = true;
            // 
            // rbAmerikan
            // 
            this.rbAmerikan.AutoSize = true;
            this.rbAmerikan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbAmerikan.Location = new System.Drawing.Point(18, 58);
            this.rbAmerikan.Name = "rbAmerikan";
            this.rbAmerikan.Size = new System.Drawing.Size(116, 29);
            this.rbAmerikan.TabIndex = 1;
            this.rbAmerikan.TabStop = true;
            this.rbAmerikan.Text = "Amerikan";
            this.rbAmerikan.UseVisualStyleBackColor = true;
            // 
            // rbHawaii
            // 
            this.rbHawaii.AutoSize = true;
            this.rbHawaii.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbHawaii.Location = new System.Drawing.Point(18, 132);
            this.rbHawaii.Name = "rbHawaii";
            this.rbHawaii.Size = new System.Drawing.Size(91, 29);
            this.rbHawaii.TabIndex = 3;
            this.rbHawaii.TabStop = true;
            this.rbHawaii.Text = "Hawaii";
            this.rbHawaii.UseVisualStyleBackColor = true;
            // 
            // rbIspanyol
            // 
            this.rbIspanyol.AutoSize = true;
            this.rbIspanyol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbIspanyol.Location = new System.Drawing.Point(18, 95);
            this.rbIspanyol.Name = "rbIspanyol";
            this.rbIspanyol.Size = new System.Drawing.Size(106, 29);
            this.rbIspanyol.TabIndex = 2;
            this.rbIspanyol.TabStop = true;
            this.rbIspanyol.Text = "İspanyol";
            this.rbIspanyol.UseVisualStyleBackColor = true;
            // 
            // rbAlman
            // 
            this.rbAlman.AutoSize = true;
            this.rbAlman.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbAlman.Location = new System.Drawing.Point(18, 169);
            this.rbAlman.Name = "rbAlman";
            this.rbAlman.Size = new System.Drawing.Size(89, 29);
            this.rbAlman.TabIndex = 4;
            this.rbAlman.TabStop = true;
            this.rbAlman.Text = "Alman";
            this.rbAlman.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(109, 277);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "( Her Biri 15 TL )";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(317, 277);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "( Her Biri 55 TL )";
            // 
            // btnEkle
            // 
            this.btnEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.Location = new System.Drawing.Point(530, 68);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(137, 192);
            this.btnEkle.TabIndex = 12;
            this.btnEkle.Text = "Siparişi Listeye Ekle =>";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // lstSiparisler
            // 
            this.lstSiparisler.FormattingEnabled = true;
            this.lstSiparisler.ItemHeight = 16;
            this.lstSiparisler.Location = new System.Drawing.Point(673, 68);
            this.lstSiparisler.Name = "lstSiparisler";
            this.lstSiparisler.Size = new System.Drawing.Size(356, 196);
            this.lstSiparisler.TabIndex = 13;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(793, 274);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(236, 36);
            this.btnSil.TabIndex = 14;
            this.btnSil.Text = "Seçili Siparişi Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblGenelToplam
            // 
            this.lblGenelToplam.AutoSize = true;
            this.lblGenelToplam.Location = new System.Drawing.Point(790, 329);
            this.lblGenelToplam.Name = "lblGenelToplam";
            this.lblGenelToplam.Size = new System.Drawing.Size(99, 16);
            this.lblGenelToplam.TabIndex = 15;
            this.lblGenelToplam.Text = "Genel Toplam :";
            // 
            // groupBoxMalzemeler
            // 
            this.groupBoxMalzemeler.Controls.Add(this.chkSalam);
            this.groupBoxMalzemeler.Controls.Add(this.chkMantar);
            this.groupBoxMalzemeler.Controls.Add(this.chkSosis);
            this.groupBoxMalzemeler.Controls.Add(this.chkZeytin);
            this.groupBoxMalzemeler.Controls.Add(this.chkPeynir);
            this.groupBoxMalzemeler.Controls.Add(this.chkMisir);
            this.groupBoxMalzemeler.Location = new System.Drawing.Point(117, 78);
            this.groupBoxMalzemeler.Name = "groupBoxMalzemeler";
            this.groupBoxMalzemeler.Size = new System.Drawing.Size(188, 182);
            this.groupBoxMalzemeler.TabIndex = 16;
            this.groupBoxMalzemeler.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 368);
            this.Controls.Add(this.groupBoxMalzemeler);
            this.Controls.Add(this.lblGenelToplam);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.lstSiparisler);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBoxPizzalar);
            this.Controls.Add(this.cmbBoyut);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxPizzalar.ResumeLayout(false);
            this.groupBoxPizzalar.PerformLayout();
            this.groupBoxMalzemeler.ResumeLayout(false);
            this.groupBoxMalzemeler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbBoyut;
        private System.Windows.Forms.CheckBox chkSalam;
        private System.Windows.Forms.CheckBox chkSosis;
        private System.Windows.Forms.CheckBox chkPeynir;
        private System.Windows.Forms.CheckBox chkMisir;
        private System.Windows.Forms.CheckBox chkZeytin;
        private System.Windows.Forms.CheckBox chkMantar;
        private System.Windows.Forms.GroupBox groupBoxPizzalar;
        private System.Windows.Forms.RadioButton rbAlman;
        private System.Windows.Forms.RadioButton rbHawaii;
        private System.Windows.Forms.RadioButton rbIspanyol;
        private System.Windows.Forms.RadioButton rbAmerikan;
        private System.Windows.Forms.RadioButton rbTurkish;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ListBox lstSiparisler;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblGenelToplam;
        private System.Windows.Forms.GroupBox groupBoxMalzemeler;
    }
}

