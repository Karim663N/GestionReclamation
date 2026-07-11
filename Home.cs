using System;
using System.Drawing;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace gestiondereclamation
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            SetupEventHandlers();
        }

        private void SetupEventHandlers()
        {
            // Connect panel click events
            soutienPanel.Click += servicePanel_Click;
            soutienTitle.Click += soutienDesc_Click;
            var rechercheMatches = this.Controls.Find("recherchePanel", true);
            if (rechercheMatches.Length > 0 && rechercheMatches[0] is Panel recherche)
            {
                recherche.Click += servicePanel_Click;
            }
            evenementsPanel.Click += servicePanel_Click;

            // Connect label click events
            soutienDesc.Click += soutienDesc_Click;
            evenementsTitle.Click += servicePanel_Click;
            evenementsDesc.Click += servicePanel_Click;

            // Connect button click events
            btnVisitUs.Click += btnVisitUs_Click;
            copyrightLabel.Click += copyrightLabel_Click;

            // Connect form load event
            this.Load += Home_Load;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            // Set form properties
            this.Text = "Faculté ITBS Nabeul";
            this.BackColor = SystemColors.Control;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // Add visit us button to content panel
            contentPanel.Controls.Add(btnVisitUs);
        }

        private void servicePanel_Click(object sender, EventArgs e)
        {
            Panel clickedPanel = sender as Panel;
            if (clickedPanel != null)
            {
                string serviceName = clickedPanel.Tag.ToString();

                // Navigate based on service type
                switch (serviceName)
                {
                    case "Soutien Étudiant":
                        // Navigate to LoginForm
                        OpenLoginForm();
                        break;
                    case "Recherche & Innovation":
                        // Keep for later implementation
                        MessageBox.Show("Votes functionality will be available soon.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    case "Événements Académiques":
                        OpenAdminLogin();
                        break;
                }
            }
        }

        private void soutienDesc_Click(object sender, EventArgs e)
        {
            // Navigate to LoginForm when description is clicked
            OpenLoginForm();
        }

        private void btnVisitUs_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://itbs.tn/";

                // Use ShellExecute to open the URL in the default browser
                ShellExecute(0, "open", url, "", "", 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open the link: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void copyrightLabel_Click(object sender, EventArgs e)
        {
            // Optional: Add functionality for copyright label click
        }

        private void topServicesPanel_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting for the services panel
        }

        // Method to open LoginForm
        private void OpenLoginForm()
        {
            try
            {
                // Check if LoginForm is already open
                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType() == typeof(LoginForm))
                    {
                        form.Activate();
                        return;
                    }
                }

                // Create and show LoginForm
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide(); // Hide the Home form
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Login form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to open Form1 (Admin)
        private void OpenForm1()
        {
            try
            {
                // Check if Form1 is already open
                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType() == typeof(Form1))
                    {
                        form.Activate();
                        return;
                    }
                }

                // Create and show Form1
                Form1 adminForm = new Form1();
                adminForm.Show();
                this.Hide(); // Hide the Home form
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Admin form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to open AdminLogin form
        private void OpenAdminLogin()
        {
            try
            {
                foreach (Form form in Application.OpenForms)
                {
                    if (form.GetType() == typeof(AdminLogin))
                    {
                        form.Activate();
                        return;
                    }
                }

                AdminLogin adminLogin = new AdminLogin();
                adminLogin.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Admin login: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        // Import ShellExecute from shell32.dll
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern bool ShellExecute(int hwnd, string lpOperation, string lpFile, string lpParameters, string lpDirectory, int nShowCmd);
    }
}