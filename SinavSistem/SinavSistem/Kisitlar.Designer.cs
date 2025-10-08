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
            textBox1 = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.CheckAlign = ContentAlignment.MiddleRight;
            checkBox1.Location = new Point(176, 470);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(269, 29);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Aynı Zamanda Sınav Olmasın";
            checkBox1.TextAlign = ContentAlignment.TopLeft;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(356, 396);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(194, 31);
            textBox1.TabIndex = 1;
            textBox1.Text = "60";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(176, 392);
            label1.Name = "label1";
            label1.Size = new Size(174, 25);
            label1.TabIndex = 2;
            label1.Text = "Sınav Süresi (Dakika)";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(380, 433);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(194, 31);
            textBox2.TabIndex = 3;
            textBox2.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(176, 433);
            label2.Name = "label2";
            label2.Size = new Size(198, 25);
            label2.TabIndex = 4;
            label2.Text = "Bekleme Süresi (Dakika)";
            // 
            // button1
            // 
            button1.Location = new Point(176, 355);
            button1.Name = "button1";
            button1.Size = new Size(174, 34);
            button1.TabIndex = 5;
            button1.Text = "Ders Düzenleme";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(176, 505);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 6;
            button2.Text = "İlerle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Kisitlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 759);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(checkBox1);
            Name = "Kisitlar";
            Text = "Kisitlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBox1;
        private TextBox textBox1;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private Button button1;
        private Button button2;
    }
}