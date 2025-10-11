namespace SinavSistem
{
    partial class DersListesiYukle2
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(266, 186);
            button1.Name = "button1";
            button1.Size = new Size(241, 320);
            button1.TabIndex = 0;
            button1.Text = "Öğrenci Listesi Menü";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(647, 186);
            button2.Name = "button2";
            button2.Size = new Size(241, 320);
            button2.TabIndex = 1;
            button2.Text = "Ders Listesi Menü";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(759, 652);
            button3.Name = "button3";
            button3.Size = new Size(129, 42);
            button3.TabIndex = 2;
            button3.Text = "İleri";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(1039, 186);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(738, 304);
            listBox1.TabIndex = 3;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 25;
            listBox2.Location = new Point(1039, 487);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(738, 304);
            listBox2.TabIndex = 4;
            // 
            // DersListesiYukle2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1825, 840);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "DersListesiYukle2";
            Text = "DersListesiYukle2";
            Load += DersListesiYukle2_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private ListBox listBox1;
        private ListBox listBox2;
    }
}