namespace SinavSistem
{
    partial class DerslikEkle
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(244, 227);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Bölüm Adı";
            textBox1.Size = new Size(325, 31);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(244, 264);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Derslik Kodu";
            textBox2.Size = new Size(325, 31);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(244, 301);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Derslik Adı";
            textBox3.Size = new Size(325, 31);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(244, 338);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Derslik Kapasitesi";
            textBox4.Size = new Size(325, 31);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(244, 375);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Enine Sıra Sayısı";
            textBox5.Size = new Size(325, 31);
            textBox5.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(244, 412);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Boyuna Sıra Sayısı";
            textBox6.Size = new Size(325, 31);
            textBox6.TabIndex = 5;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(244, 449);
            textBox7.Name = "textBox7";
            textBox7.PlaceholderText = "Sınıf ID";
            textBox7.Size = new Size(325, 31);
            textBox7.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(457, 486);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 7;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            // 
            // DerslikEkle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(908, 811);
            Controls.Add(button1);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "DerslikEkle";
            Text = "DerslikEkle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private Button button1;
    }
}