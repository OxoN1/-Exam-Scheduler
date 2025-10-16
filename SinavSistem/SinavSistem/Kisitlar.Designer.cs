namespace SinavSistem
{
    partial class Kisitlar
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
            checkBox1 = new CheckBox();
            textBox2 = new TextBox();
            label2 = new Label();
            button2 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.CheckAlign = ContentAlignment.MiddleRight;
            checkBox1.Location = new Point(179, 278);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(269, 29);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Aynı Zamanda Sınav Olmasın";
            checkBox1.TextAlign = ContentAlignment.TopLeft;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(383, 153);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(194, 31);
            textBox2.TabIndex = 3;
            textBox2.Text = "15";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(179, 156);
            label2.Name = "label2";
            label2.Size = new Size(198, 25);
            label2.TabIndex = 4;
            label2.Text = "Bekleme Süresi (Dakika)";
            // 
            // button2
            // 
            button2.Location = new Point(173, 322);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 6;
            button2.Text = "İlerle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(179, 116);
            label1.Name = "label1";
            label1.Size = new Size(175, 25);
            label1.TabIndex = 7;
            label1.Text = "Sınav Başlangıç Saati";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(383, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(194, 31);
            textBox1.TabIndex = 8;
            textBox1.Text = "08:00";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(179, 199);
            label3.Name = "label3";
            label3.Size = new Size(106, 25);
            label3.TabIndex = 9;
            label3.Text = "Sınav Süresi";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(383, 193);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(194, 31);
            textBox3.TabIndex = 10;
            textBox3.Text = "75";
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(179, 236);
            label4.Name = "label4";
            label4.Size = new Size(134, 25);
            label4.TabIndex = 11;
            label4.Text = "Sınav Bitiş Saati";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(383, 233);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(194, 31);
            textBox4.TabIndex = 12;
            textBox4.Text = "17:00";
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // Kisitlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1011, 587);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(checkBox1);
            Name = "Kisitlar";
            Text = "Kisitlar";
            Load += Kisitlar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBox1;
        private TextBox textBox2;
        private Label label2;
        private Button button2;
        private Label label1;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
    }
}