using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace PasswordResetBruteForce
{
    public partial class MainForm : Form
    {
        private readonly PasswordGenerator passwordGenerator =
            new PasswordGenerator();

        private readonly PasswordHasher passwordHasher =
            new PasswordHasher();

        private readonly BruteForceEngine bruteForceEngine =
            new BruteForceEngine();
        private readonly PerformanceLogger performanceLogger =
    new PerformanceLogger();

        private readonly System.Windows.Forms.Timer progressTimer =
    new System.Windows.Forms.Timer();

        public MainForm()
        {
            InitializeComponent();

            progressTimer.Interval = 50;

            progressTimer.Tick += ProgressTimer_Tick;
        }

        private void ProgressTimer_Tick(
            object? sender,
            EventArgs e)
        {
            if (progressBarAttack.Value < 95)
            {
                progressBarAttack.Value++;

                label3.Text =
                    $"Progress: {progressBarAttack.Value}%";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password =
    passwordGenerator.GeneratePassword();

            string hash =
                passwordHasher.HashPassword(password);

            textBox1.Text = password;
            textBox2.Text = hash;

            txtFoundPassword.Clear();
            txtResults.Clear();

            progressBarAttack.Value = 0;

            label3.Text =
                "Progress: 0%";

            label4.Text =
                "Elapsed Time: 00:00:00";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Generate a password first.");

                return;
            }

            progressBarAttack.Value = 0;

            label3.Text =
                "Progress: 0%";

            progressTimer.Start();

            var stopwatch =
                Stopwatch.StartNew();

            string? foundPassword =
                bruteForceEngine.FindPassword(
                    textBox2.Text);

            stopwatch.Stop();

            progressTimer.Stop();

            progressBarAttack.Value = 100;

            label3.Text =
                "Progress: 100%";

            txtFoundPassword.Text =
                foundPassword ?? "Not Found";

            if (foundPassword != null)
            {
                performanceLogger.AddResult(
                    "Single Thread",
                    stopwatch.Elapsed.TotalSeconds);

                txtResults.Text =
                    performanceLogger.GetLog();
            }
            else
            {
                txtResults.Text =
                    "Password not found";
            }

            label4.Text =
                $"Elapsed Time: {stopwatch.Elapsed}";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Generate a password first.");

                return;
            }

            progressBarAttack.Value = 0;

            label3.Text =
                "Progress: 0%";

            progressTimer.Start();

            var stopwatch =
                Stopwatch.StartNew();

            string? foundPassword =
                bruteForceEngine.FindPasswordMultiThread(
                    textBox2.Text);

            stopwatch.Stop();

            progressTimer.Stop();

            progressBarAttack.Value = 100;

            label3.Text =
                "Progress: 100%";

            txtFoundPassword.Text =
                foundPassword ?? "Not Found";

            if (foundPassword != null)
            {
                performanceLogger.AddResult(
                    "Multi Thread",
                    stopwatch.Elapsed.TotalSeconds);

                txtResults.Text =
                    performanceLogger.GetLog();
            }
            else
            {
                txtResults.Text =
                    "Password not found";
            }

            label4.Text =
                $"Elapsed Time: {stopwatch.Elapsed}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bruteForceEngine.Stop();

            progressTimer.Stop();

            txtResults.Text =
                "Attack stopped by user";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFoundPassword_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtResults_TextChanged(
            object sender,
            EventArgs e)
        {

        }
    }
}