namespace WindowsFormsApp6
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
            labelMarka = new Label();
            textBox1 = new TextBox();
            labelModel = new Label();
            textBox2 = new TextBox();
            labelRenk = new Label();
            textBox3 = new TextBox();
            labelUretimYili = new Label();
            textBox4 = new TextBox();
            labelKapiSayisi = new Label();
            textBox5 = new TextBox();
            labelYakitTuru = new Label();
            textBox6 = new TextBox();
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            //
            // labelMarka
            //
            labelMarka.AutoSize = true;
            labelMarka.Location = new Point(30, 33);
            labelMarka.Name = "labelMarka";
            labelMarka.TabIndex = 0;
            labelMarka.Text = "Marka";
            //
            // textBox1
            //
            textBox1.Location = new Point(140, 30);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 27);
            textBox1.TabIndex = 1;
            //
            // labelModel
            //
            labelModel.AutoSize = true;
            labelModel.Location = new Point(30, 73);
            labelModel.Name = "labelModel";
            labelModel.TabIndex = 2;
            labelModel.Text = "Model";
            //
            // textBox2
            //
            textBox2.Location = new Point(140, 70);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 27);
            textBox2.TabIndex = 3;
            //
            // labelRenk
            //
            labelRenk.AutoSize = true;
            labelRenk.Location = new Point(30, 113);
            labelRenk.Name = "labelRenk";
            labelRenk.TabIndex = 4;
            labelRenk.Text = "Renk";
            //
            // textBox3
            //
            textBox3.Location = new Point(140, 110);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 27);
            textBox3.TabIndex = 5;
            //
            // labelUretimYili
            //
            labelUretimYili.AutoSize = true;
            labelUretimYili.Location = new Point(30, 153);
            labelUretimYili.Name = "labelUretimYili";
            labelUretimYili.TabIndex = 6;
            labelUretimYili.Text = "Üretim Yılı";
            //
            // textBox4
            //
            textBox4.Location = new Point(140, 150);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(200, 27);
            textBox4.TabIndex = 7;
            //
            // labelKapiSayisi
            //
            labelKapiSayisi.AutoSize = true;
            labelKapiSayisi.Location = new Point(30, 193);
            labelKapiSayisi.Name = "labelKapiSayisi";
            labelKapiSayisi.TabIndex = 8;
            labelKapiSayisi.Text = "Kapı Sayısı";
            //
            // textBox5
            //
            textBox5.Location = new Point(140, 190);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(200, 27);
            textBox5.TabIndex = 9;
            //
            // labelYakitTuru
            //
            labelYakitTuru.AutoSize = true;
            labelYakitTuru.Location = new Point(30, 233);
            labelYakitTuru.Name = "labelYakitTuru";
            labelYakitTuru.TabIndex = 10;
            labelYakitTuru.Text = "Yakıt Türü";
            //
            // textBox6
            //
            textBox6.Location = new Point(140, 230);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(200, 27);
            textBox6.TabIndex = 11;
            //
            // button1
            //
            button1.Location = new Point(140, 275);
            button1.Name = "button1";
            button1.Size = new Size(150, 35);
            button1.TabIndex = 12;
            button1.Text = "Bilgileri Getir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            //
            // label1
            //
            label1.Location = new Point(30, 330);
            label1.Name = "label1";
            label1.Size = new Size(360, 150);
            label1.TabIndex = 13;
            label1.Text = "";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 500);
            Controls.Add(labelMarka);
            Controls.Add(textBox1);
            Controls.Add(labelModel);
            Controls.Add(textBox2);
            Controls.Add(labelRenk);
            Controls.Add(textBox3);
            Controls.Add(labelUretimYili);
            Controls.Add(textBox4);
            Controls.Add(labelKapiSayisi);
            Controls.Add(textBox5);
            Controls.Add(labelYakitTuru);
            Controls.Add(textBox6);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelMarka;
        private TextBox textBox1;
        private Label labelModel;
        private TextBox textBox2;
        private Label labelRenk;
        private TextBox textBox3;
        private Label labelUretimYili;
        private TextBox textBox4;
        private Label labelKapiSayisi;
        private TextBox textBox5;
        private Label labelYakitTuru;
        private TextBox textBox6;
        private Button button1;
        private Label label1;
    }
}
