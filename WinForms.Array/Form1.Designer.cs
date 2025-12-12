namespace WinForms.Array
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
            label1 = new Label();
            button1 = new Button();
            labelcount = new Label();
            labelsum = new Label();
            labelavg = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(130, 29);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 0;
            label1.Text = "กรอกข้อมูลตัวเลข";
            // 
            // button1
            // 
            button1.Location = new Point(347, 92);
            button1.Name = "button1";
            button1.Size = new Size(166, 87);
            button1.TabIndex = 1;
            button1.Text = "ประมวลผล";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelcount
            // 
            labelcount.AutoSize = true;
            labelcount.Font = new Font("Segoe UI", 13F);
            labelcount.Location = new Point(553, 63);
            labelcount.Name = "labelcount";
            labelcount.Size = new Size(119, 30);
            labelcount.TabIndex = 2;
            labelcount.Text = "จำนวนข้อมูล";
            // 
            // labelsum
            // 
            labelsum.AutoSize = true;
            labelsum.Font = new Font("Segoe UI", 13F);
            labelsum.Location = new Point(552, 98);
            labelsum.Name = "labelsum";
            labelsum.Size = new Size(69, 30);
            labelsum.TabIndex = 3;
            labelsum.Text = "ผลรวม";
            // 
            // labelavg
            // 
            labelavg.AutoSize = true;
            labelavg.Font = new Font("Segoe UI", 13F);
            labelavg.Location = new Point(554, 137);
            labelavg.Name = "labelavg";
            labelavg.Size = new Size(80, 30);
            labelavg.TabIndex = 4;
            labelavg.Text = "ค่าเฉลี่ย";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(77, 68);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(264, 531);
            textBox1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(554, 167);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 6;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(554, 187);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1255, 675);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(labelavg);
            Controls.Add(labelsum);
            Controls.Add(labelcount);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label labelcount;
        private Label labelsum;
        private Label labelavg;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
    }
}
