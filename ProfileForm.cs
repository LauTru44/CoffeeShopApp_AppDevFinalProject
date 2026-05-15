using SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    public partial class ProfileForm : Form
    {
        private HomeForm home;
        public ProfileForm(HomeForm homeForm)
        {
            InitializeComponent();
            home = homeForm;
            LoadProfile();
            LoadPoints();
            btnViewRewards.Visible = IsRewardsMember();
        }
        private void LoadProfile()
        {
            CustomersTableAdapter adapter = new CustomersTableAdapter();

            var customer = adapter.GetData()
                .FirstOrDefault(c => c.CustomerId == CurrentUser.UserId);

            if (customer != null)
            {
                lblName.Text = customer.Name;
                lblEmail.Text = customer.Email;
                lblPhone.Text = customer.Phone;
            }
            else
            {
                MessageBox.Show(Strings.ProfileError);
            }
        }

        private void LoadPoints()
        {
            LoyaltyAccountsTableAdapter adapter = new LoyaltyAccountsTableAdapter();

            var loyalty = adapter.GetData()
                .FirstOrDefault(l => l.CustomerId == CurrentUser.UserId);

            if (loyalty != null)
            {
                lblPoints.Text = loyalty.Points.ToString();
            }
            else
            {
                lblPoints.Text = Strings.NotMember;
            }
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
        }

        private void back_Click(object sender, EventArgs e)
        {
            home.Show();
            this.Close();
        }
        private bool IsRewardsMember()
        {
            LoyaltyAccountsTableAdapter adapter = new LoyaltyAccountsTableAdapter();

            return adapter.GetData()
                .Any(l => l.CustomerId == CurrentUser.UserId);
        }

        private void btnViewRewards_Click(object sender, EventArgs e)
        {
            RewardsForm rewards = new RewardsForm();
            rewards.Show();
        }
    }
}
