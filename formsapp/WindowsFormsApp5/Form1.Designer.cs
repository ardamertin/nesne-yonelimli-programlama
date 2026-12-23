namespace WindowsFormsApp5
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
            labelAd = new Label();
            textBox1 = new TextBox();
            labelSoyad = new Label();
            textBox2 = new TextBox();
            labelOgrenciNo = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            //
            // labelAd
            //
            labelAd.AutoSize = true;
            labelAd.Location = new Point(30, 33);
            labelAd.Name = "labelAd";
            labelAd.Size = new Size(26, 20);
            labelAd.TabIndex = 0;
            labelAd.Text = "Ad";
            //
            // textBox1
            //
            textBox1.Location = new Point(140, 30);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 27);
            textBox1.TabIndex = 1;
            //
            // labelSoyad
            //
            labelSoyad.AutoSize = true;
            labelSoyad.Location = new Point(30, 73);
            labelSoyad.Name = "labelSoyad";
            labelSoyad.Size = new Size(48, 20);
            labelSoyad.TabIndex = 2;
            labelSoyad.Text = "Soyad";
            //
            // textBox2
            //
            textBox2.Location = new Point(140, 70);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 27);
            textBox2.TabIndex = 3;
            //
            // labelOgrenciNo
            //
            labelOgrenciNo.AutoSize = true;
            labelOgrenciNo.Location = new Point(30, 113);
            labelOgrenciNo.Name = "labelOgrenciNo";
            labelOgrenciNo.Size = new Size(90, 20);
            labelOgrenciNo.TabIndex = 4;
            labelOgrenciNo.Text = "Ogrenci No";
            //
            // textBox3
            //
            textBox3.Location = new Point(140, 110);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 27);
            textBox3.TabIndex = 5;
            //
            // button1
            //
            button1.Location = new Point(140, 155);
            button1.Name = "button1";
            button1.Size = new Size(150, 35);
            button1.TabIndex = 6;
            button1.Text = "Bilgileri Getir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            //
            // label1
            //
            label1.Location = new Point(30, 210);
            label1.Name = "label1";
            label1.Size = new Size(360, 100);
            label1.TabIndex = 7;
            label1.Text = "";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 340);
            Controls.Add(labelAd);
            Controls.Add(textBox1);
            Controls.Add(labelSoyad);
            Controls.Add(textBox2);
            Controls.Add(labelOgrenciNo);
            Controls.Add(textBox3);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAd;
        private TextBox textBox1;
        private Label labelSoyad;
        private TextBox textBox2;
        private Label labelOgrenciNo;
        private TextBox textBox3;
        private Button button1;
        private Label label1;
    }
}
