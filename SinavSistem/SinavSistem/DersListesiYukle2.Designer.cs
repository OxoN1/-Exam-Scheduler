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
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.Location = new Point(266, 186);
            button1.Name = "button1";
            button1.Size = new Size(241, 320);
            button1.TabIndex = 0;
            button1.Text = "Ders Listesi Görüntüle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button2.Location = new Point(647, 186);
            button2.Name = "button2";
            button2.Size = new Size(241, 320);
            button2.TabIndex = 1;
            button2.Text = "Öğrenci Listesi Görüntüle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button3.Location = new Point(510, 568);
            button3.Name = "button3";
            button3.Size = new Size(125, 49);
            button3.TabIndex = 2;
            button3.Text = "İleri";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // DersListesiYukle2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1175, 710);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            MinimumSize = new Size(800, 500);
            Name = "DersListesiYukle2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ders ve Öğrenci Listesi Yönetimi";
            Load += DersListesiYukle2_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
    }
}