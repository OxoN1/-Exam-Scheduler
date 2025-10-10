namespace SinavSistem
{
    partial class DersListesiYukle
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
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(372, 187);
            button1.Name = "button1";
            button1.Size = new Size(292, 368);
            button1.TabIndex = 0;
            button1.Text = "Öğrenci Listesi Yükle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(720, 187);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(651, 454);
            listBox1.TabIndex = 1;
            // 
            // DersListesiYukle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1525, 746);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Name = "DersListesiYukle";
            Text = "DersListesiYukle";
            Load += DersListesiYukle_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private ListBox listBox1;
    }
}