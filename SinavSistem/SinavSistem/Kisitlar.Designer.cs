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
            comboBox1 = new ComboBox();
            label5 = new Label();
            checkBoxPazartesi = new CheckBox();
            checkBoxSali = new CheckBox();
            checkBoxCarsamba = new CheckBox();
            checkBoxPersembe = new CheckBox();
            checkBoxCuma = new CheckBox();
            checkBoxCumartesi = new CheckBox();
            checkBoxPazar = new CheckBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dateTimePickerBaslangic = new DateTimePicker();
            dateTimePickerBitis = new DateTimePicker();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.CheckAlign = ContentAlignment.MiddleRight;
            checkBox1.Location = new Point(143, 211);
            checkBox1.Margin = new Padding(2, 2, 2, 2);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(206, 23);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Çakışma Kontrolü Yapılsın";
            checkBox1.TextAlign = ContentAlignment.TopLeft;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(306, 116);
            textBox2.Margin = new Padding(2, 2, 2, 2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(156, 26);
            textBox2.TabIndex = 3;
            textBox2.Text = "15";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 119);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(153, 19);
            label2.TabIndex = 4;
            label2.Text = "Bekleme Süresi (Dakika)";
            // 
            // button2
            // 
            button2.Location = new Point(138, 311);
            button2.Margin = new Padding(2, 2, 2, 2);
            button2.Name = "button2";
            button2.Size = new Size(90, 26);
            button2.TabIndex = 6;
            button2.Text = "İlerle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 88);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(134, 19);
            label1.TabIndex = 7;
            label1.Text = "Sınav Başlangıç Saati";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(306, 88);
            textBox1.Margin = new Padding(2, 2, 2, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(156, 26);
            textBox1.TabIndex = 8;
            textBox1.Text = "08:00";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 151);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(81, 19);
            label3.TabIndex = 9;
            label3.Text = "Sınav Süresi";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(306, 147);
            textBox3.Margin = new Padding(2, 2, 2, 2);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(156, 26);
            textBox3.TabIndex = 10;
            textBox3.Text = "75";
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(143, 179);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(103, 19);
            label4.TabIndex = 11;
            label4.Text = "Sınav Bitiş Saati";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(306, 177);
            textBox4.Margin = new Padding(2, 2, 2, 2);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(156, 26);
            textBox4.TabIndex = 12;
            textBox4.Text = "17:00";
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(306, 56);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(156, 27);
            comboBox1.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(144, 56);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(84, 19);
            label5.TabIndex = 14;
            label5.Text = "Sınavın Türü";
            // 
            // checkBoxPazartesi
            // 
            checkBoxPazartesi.AutoSize = true;
            checkBoxPazartesi.Checked = true;
            checkBoxPazartesi.CheckState = CheckState.Checked;
            checkBoxPazartesi.Location = new Point(484, 88);
            checkBoxPazartesi.Name = "checkBoxPazartesi";
            checkBoxPazartesi.Size = new Size(92, 23);
            checkBoxPazartesi.TabIndex = 15;
            checkBoxPazartesi.Text = "Pazartesi";
            checkBoxPazartesi.UseVisualStyleBackColor = true;
            // 
            // checkBoxSali
            // 
            checkBoxSali.AutoSize = true;
            checkBoxSali.Checked = true;
            checkBoxSali.CheckState = CheckState.Checked;
            checkBoxSali.Location = new Point(484, 117);
            checkBoxSali.Name = "checkBoxSali";
            checkBoxSali.Size = new Size(64, 23);
            checkBoxSali.TabIndex = 16;
            checkBoxSali.Text = "Salı";
            checkBoxSali.UseVisualStyleBackColor = true;
            // 
            // checkBoxCarsamba
            // 
            checkBoxCarsamba.AutoSize = true;
            checkBoxCarsamba.Checked = true;
            checkBoxCarsamba.CheckState = CheckState.Checked;
            checkBoxCarsamba.Location = new Point(484, 146);
            checkBoxCarsamba.Name = "checkBoxCarsamba";
            checkBoxCarsamba.Size = new Size(90, 23);
            checkBoxCarsamba.TabIndex = 17;
            checkBoxCarsamba.Text = "Çarşamba";
            checkBoxCarsamba.UseVisualStyleBackColor = true;
            // 
            // checkBoxPersembe
            // 
            checkBoxPersembe.AutoSize = true;
            checkBoxPersembe.Checked = true;
            checkBoxPersembe.CheckState = CheckState.Checked;
            checkBoxPersembe.Location = new Point(484, 175);
            checkBoxPersembe.Name = "checkBoxPersembe";
            checkBoxPersembe.Size = new Size(90, 23);
            checkBoxPersembe.TabIndex = 18;
            checkBoxPersembe.Text = "Perşembe";
            checkBoxPersembe.UseVisualStyleBackColor = true;
            // 
            // checkBoxCuma
            // 
            checkBoxCuma.AutoSize = true;
            checkBoxCuma.Checked = true;
            checkBoxCuma.CheckState = CheckState.Checked;
            checkBoxCuma.Location = new Point(484, 204);
            checkBoxCuma.Name = "checkBoxCuma";
            checkBoxCuma.Size = new Size(68, 23);
            checkBoxCuma.TabIndex = 19;
            checkBoxCuma.Text = "Cuma";
            checkBoxCuma.UseVisualStyleBackColor = true;
            // 
            // checkBoxCumartesi
            // 
            checkBoxCumartesi.AutoSize = true;
            checkBoxCumartesi.Checked = true;
            checkBoxCumartesi.CheckState = CheckState.Checked;
            checkBoxCumartesi.Location = new Point(484, 233);
            checkBoxCumartesi.Name = "checkBoxCumartesi";
            checkBoxCumartesi.Size = new Size(99, 23);
            checkBoxCumartesi.TabIndex = 20;
            checkBoxCumartesi.Text = "Cumartesi";
            checkBoxCumartesi.UseVisualStyleBackColor = true;
            // 
            // checkBoxPazar
            // 
            checkBoxPazar.AutoSize = true;
            checkBoxPazar.Checked = true;
            checkBoxPazar.CheckState = CheckState.Checked;
            checkBoxPazar.Location = new Point(484, 262);
            checkBoxPazar.Name = "checkBoxPazar";
            checkBoxPazar.Size = new Size(64, 23);
            checkBoxPazar.TabIndex = 21;
            checkBoxPazar.Text = "Pazar";
            checkBoxPazar.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(484, 56);
            label6.Name = "label6";
            label6.Size = new Size(167, 19);
            label6.TabIndex = 22;
            label6.Text = "Sınav Yapılacak Günler:";

            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(143, 20);
            label7.Name = "label7";
            label7.Size = new Size(157, 19);
            label7.TabIndex = 23;
            label7.Text = "Program Başlangıç Tarihi";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(143, 50);
            label8.Name = "label8";
            label8.Size = new Size(135, 19);
            label8.TabIndex = 24;
            label8.Text = "Program Bitiş Tarihi";
            // 
            // dateTimePickerBaslangic
            // 
            dateTimePickerBaslangic.Format = DateTimePickerFormat.Short;
            dateTimePickerBaslangic.Location = new Point(306, 16);
            dateTimePickerBaslangic.Name = "dateTimePickerBaslangic";
            dateTimePickerBaslangic.Size = new Size(156, 26);
            dateTimePickerBaslangic.TabIndex = 25;
            // 
            // dateTimePickerBitis
            // 
            dateTimePickerBitis.Format = DateTimePickerFormat.Short;
            dateTimePickerBitis.Location = new Point(306, 46);
            dateTimePickerBitis.Name = "dateTimePickerBitis";
            dateTimePickerBitis.Size = new Size(156, 26);
            dateTimePickerBitis.TabIndex = 26;
            // 
            // Kisitlar
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 446);
            Controls.Add(dateTimePickerBitis);
            Controls.Add(dateTimePickerBaslangic);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(checkBoxPazar);
            Controls.Add(checkBoxCumartesi);
            Controls.Add(checkBoxCuma);
            Controls.Add(checkBoxPersembe);
            Controls.Add(checkBoxCarsamba);
            Controls.Add(checkBoxSali);
            Controls.Add(checkBoxPazartesi);
            Controls.Add(label5);
            Controls.Add(comboBox1);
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
            Margin = new Padding(2, 2, 2, 2);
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
        private ComboBox comboBox1;
        private Label label5;
        private CheckBox checkBoxPazartesi;
        private CheckBox checkBoxSali;
        private CheckBox checkBoxCarsamba;
        private CheckBox checkBoxPersembe;
        private CheckBox checkBoxCuma;
        private CheckBox checkBoxCumartesi;
        private CheckBox checkBoxPazar;
        private Label label6;
        private Label label7;
        private Label label8;
        private DateTimePicker dateTimePickerBaslangic;
        private DateTimePicker dateTimePickerBitis;
    }
}