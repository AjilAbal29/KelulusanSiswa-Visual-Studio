namespace KelulusanSiswa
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
            buttonCek = new Button();
            label1 = new Label();
            textBoxNilai = new TextBox();
            labelHasil = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // buttonCek
            // 
            buttonCek.Location = new Point(400, 225);
            buttonCek.Name = "buttonCek";
            buttonCek.Size = new Size(75, 23);
            buttonCek.TabIndex = 0;
            buttonCek.Text = "Cek";
            buttonCek.UseVisualStyleBackColor = true;
            buttonCek.Click += buttonCek_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(303, 196);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 1;
            label1.Text = "Masukkan Nilai:";
            label1.Click += label1_Click;
            // 
            // textBoxNilai
            // 
            textBoxNilai.Location = new Point(400, 196);
            textBoxNilai.Name = "textBoxNilai";
            textBoxNilai.Size = new Size(100, 23);
            textBoxNilai.TabIndex = 2;
            // 
            // labelHasil
            // 
            labelHasil.AutoSize = true;
            labelHasil.Location = new Point(400, 271);
            labelHasil.Name = "labelHasil";
            labelHasil.Size = new Size(0, 15);
            labelHasil.TabIndex = 3;
            labelHasil.Click += label2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(352, 169);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 4;
            label2.Text = "Nama:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(400, 161);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 5;
            textBox1.Text = "emir";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(labelHasil);
            Controls.Add(textBoxNilai);
            Controls.Add(label1);
            Controls.Add(buttonCek);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCek;
        private Label label1;
        private TextBox textBoxNilai;
        private Label labelHasil;
        private Label label2;
        private TextBox textBox1;
    }
}
