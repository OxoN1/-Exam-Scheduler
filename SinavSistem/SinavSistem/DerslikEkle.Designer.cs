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
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            button1 = new Button();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(247, 263);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Derslik Kodu";
            textBox2.Size = new Size(325, 31);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(247, 308);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Derslik Adı";
            textBox3.Size = new Size(325, 31);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(247, 353);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Derslik Kapasitesi";
            textBox4.Size = new Size(325, 31);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(247, 398);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Enine Sıra Sayısı";
            textBox5.Size = new Size(325, 31);
            textBox5.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(247, 443);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Boyuna Sıra Sayısı";
            textBox6.Size = new Size(325, 31);
            textBox6.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(461, 489);
            button1.Name = "button1";
            button1.Size = new Size(111, 42);
            button1.TabIndex = 7;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(247, 217);
            comboBox1.Margin = new Padding(4, 5, 4, 5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(323, 33);
            comboBox1.TabIndex = 8;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(620, 25);
            listBox1.Margin = new Padding(4, 5, 4, 5);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(795, 754);
            listBox1.TabIndex = 9;
            // 
            // DerslikEkle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1434, 812);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Name = "DerslikEkle";
            Text = "DerslikEkle";
            Load += DerslikEkle_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button button1;
        private ComboBox comboBox1;
        private ListBox listBox1;
    }
}