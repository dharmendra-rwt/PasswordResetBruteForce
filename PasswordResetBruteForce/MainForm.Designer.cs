namespace PasswordResetBruteForce
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            progressBarAttack = new ProgressBar();
            txtFoundPassword = new TextBox();
            txtResults = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 9);
            label1.Name = "label1";
            label1.Size = new Size(146, 20);
            label1.TabIndex = 14;
            label1.Text = "Generated Password:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 63);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 13;
            label2.Text = "Password Hash:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 139);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 12;
            label3.Text = "Progress: 0%";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 169);
            label4.Name = "label4";
            label4.Size = new Size(159, 20);
            label4.TabIndex = 11;
            label4.Text = "Elapsed Time: 00:00:00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(2, 204);
            label5.Name = "label5";
            label5.Size = new Size(118, 20);
            label5.TabIndex = 10;
            label5.Text = "Found Password:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 268);
            label6.Name = "label6";
            label6.Size = new Size(58, 20);
            label6.TabIndex = 9;
            label6.Text = "Results:";
            label6.Click += label6_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(212, 9);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(179, 27);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(144, 46);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(294, 75);
            textBox2.TabIndex = 7;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(505, 12);
            button1.Name = "button1";
            button1.Size = new Size(169, 29);
            button1.TabIndex = 6;
            button1.Text = "Generate Password";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(505, 63);
            button2.Name = "button2";
            button2.Size = new Size(169, 29);
            button2.TabIndex = 5;
            button2.Text = "Single Thread Test";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(505, 115);
            button3.Name = "button3";
            button3.Size = new Size(160, 29);
            button3.TabIndex = 4;
            button3.Text = "Multi Thread Test";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(529, 160);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 3;
            button4.Text = "Stop";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // progressBarAttack
            // 
            progressBarAttack.Location = new Point(542, 233);
            progressBarAttack.Name = "progressBarAttack";
            progressBarAttack.Size = new Size(287, 29);
            progressBarAttack.TabIndex = 2;
            // 
            // txtFoundPassword
            // 
            txtFoundPassword.Location = new Point(160, 204);
            txtFoundPassword.Name = "txtFoundPassword";
            txtFoundPassword.ReadOnly = true;
            txtFoundPassword.Size = new Size(215, 27);
            txtFoundPassword.TabIndex = 1;
            txtFoundPassword.TextChanged += txtFoundPassword_TextChanged;
            // 
            // txtResults
            // 
            txtResults.Location = new Point(108, 265);
            txtResults.Multiline = true;
            txtResults.Name = "txtResults";
            txtResults.ReadOnly = true;
            txtResults.Size = new Size(305, 47);
            txtResults.TabIndex = 0;
            txtResults.TextChanged += txtResults_TextChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 653);
            Controls.Add(txtResults);
            Controls.Add(txtFoundPassword);
            Controls.Add(progressBarAttack);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Reset Brute Force";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;

        private TextBox textBox1;
        private TextBox textBox2;

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;

        private ProgressBar progressBarAttack;
        private TextBox txtFoundPassword;
        private TextBox txtResults;
    }
}