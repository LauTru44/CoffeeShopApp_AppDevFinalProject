using SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Globalization;
using SweetBeanHomeScreen.Properties;


namespace SweetBeanHomeScreen
{
    
    public partial class LoginForm : Form
    {  
        private bool isLoading = true;
    
        public LoginForm()
        {
  
           InitializeComponent();
            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            CustomersTableAdapter adapter = new CustomersTableAdapter();
            var customers = adapter.GetData();

            var user = customers.FirstOrDefault(c =>
                c.Email == txtEmail.Text.Trim() &&
                c.Password == txtPassword.Text.Trim());

            if (user != null)
            {
                MessageBox.Show(Strings.LoginSuccessful);
                HomeForm home = new HomeForm(); //Enter the home form after login
                CurrentUser.UserId = user.CustomerId;
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(Strings.InvalidEmail);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmailR.Text.Trim();
            string password = txtPasswordR.Text.Trim();

            if (!Regex.IsMatch(name, @"^[A-Za-zÀ-ÿ\s'-]{2,100}$"))
            {
                MessageBox.Show(Strings.InvalidName);
                txtName.Focus();
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show(Strings.InvalidPhone);
                txtPhone.Focus();
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show(Strings.ErrorEmail);
                txtEmailR.Focus();
                return;
            }

            if (!Regex.IsMatch(password, @"^.{6,}$"))
            {
                MessageBox.Show(Strings.PasswordLength);
                txtPasswordR.Focus();
                return;
            }

            CustomersTableAdapter adapter = new CustomersTableAdapter();
            var customers = adapter.GetData();

            if (customers.Any(c => c.Email.ToLower() == email.ToLower()))
            {
                MessageBox.Show(Strings.DuplicateAccount);
                txtEmailR.Focus();
                return;
            }

            adapter.Insert(name, phone, email, password);

            MessageBox.Show(Strings.AccountSuccess);

            txtName.Clear();
            txtPhone.Clear();
            txtEmailR.Clear();
            txtPasswordR.Clear();

        }

        private void languageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;

            switch(languageComboBox.SelectedIndex) {
                case 0:
                   LanguageManager.SetLanguage("en");
                    
                    break;

                case 1:
                    LanguageManager.SetLanguage("fr-CA");
                    
                    break;

                case 2:
                    LanguageManager.SetLanguage("es");
                   
                    break;

            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            isLoading = true;

            languageComboBox.Items.Add("English (CA)");
            languageComboBox.Items.Add("French (CA)");
            languageComboBox.Items.Add("Spanish");

            string lang = Properties.Settings.Default.Language;

            switch (lang)
            {
                case "es":
                    languageComboBox.SelectedIndex = 2;
                    break;

                case "fr-CA":
                    languageComboBox.SelectedIndex = 1;
                    break;

                default:
                    languageComboBox.SelectedIndex = 0;
                    break;

            }
            isLoading = false;
        }

        public void ApplyLanguage()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));

            resources.ApplyResources(this, "$this");

            ApplyResourcesToControls(resources, this.Controls);
        }

        private void ApplyResourcesToControls(System.ComponentModel.ComponentResourceManager resources, Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                resources.ApplyResources(c, c.Name);

                if (c.HasChildren)
                {
                    ApplyResourcesToControls(resources, c.Controls);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }


    }
}
