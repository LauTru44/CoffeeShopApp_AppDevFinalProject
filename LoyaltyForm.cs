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
    public partial class LoyaltyForm : Form
    {
        DateTime birthday;
        public LoyaltyForm()
        {
            InitializeComponent();
        }

        private void joinButton_Click(object sender, EventArgs e)
        {

            int customerId = CurrentUser.UserId;

            LoyaltyAccountsTableAdapter adapter = new LoyaltyAccountsTableAdapter();

            var existing = adapter.GetData()
                .FirstOrDefault(l => l.CustomerId == customerId);

            if (existing != null)
            {
                MessageBox.Show(Strings.DuplicateLoyalty); //This shouldnt happen but just in case
                return;
            }

            adapter.Insert(customerId, birthday, 0, DateTime.Now);

            MessageBox.Show(Strings.JoinSuccess);
            this.Close();
        }

        private void birthdayCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            birthday = birthdayCalendar.SelectionStart;
        }
    }
}
