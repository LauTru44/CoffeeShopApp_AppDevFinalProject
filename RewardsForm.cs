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
    public partial class RewardsForm : Form
    {
        private int currentPoints;
        public RewardsForm()
        {
            InitializeComponent();
            LoadPoints();
        }
        private void LoadPoints()
        {
            LoyaltyAccountsTableAdapter adapter = new LoyaltyAccountsTableAdapter();

            var loyalty = adapter.GetData()
                .FirstOrDefault(l => l.CustomerId == CurrentUser.UserId);

            if (loyalty == null)
            {
                MessageBox.Show(Strings.NotMember);
                this.Close();
                return;
            }

            currentPoints = loyalty.Points;

            progressBarRewards.Minimum = 0;
            progressBarRewards.Maximum = 100;
            progressBarRewards.Value = Math.Min(currentPoints, 100);

            lblPoints.Text = "Points: " + currentPoints;

            btnFreeDrink.Enabled = currentPoints >= 25;
            btnFreeDessert.Enabled = currentPoints >= 50;
            btnFreeSandwich.Enabled = currentPoints >= 100;
        }
        private void RedeemReward(int cost, string rewardName)
        {
            if (currentPoints < cost)
            {
                MessageBox.Show(Strings.NotEnoughPoints);
                return;
            }

            ProductsTableAdapter productsAdapter = new ProductsTableAdapter();

            var product = productsAdapter.GetData()
                .FirstOrDefault(p => p.ProductName == rewardName);

            if (product == null)
            {
                MessageBox.Show(Strings.RewardProduct);
                return;
            }

            LoyaltyAccountsTableAdapter loyaltyAdapter = new LoyaltyAccountsTableAdapter();

            int newPoints = currentPoints - cost;

            loyaltyAdapter.UpdatePoints(newPoints, CurrentUser.UserId);

            Cart.Items.Add(new CartItem
            {
                ProductID = product.ProductId,
                ProductName = product.ProductName,
                SizeId = 0,
                Size = "",
                Quantity = 1,
                BasePrice = 0.00M,
                TotalPrice = 0.00M
            });

            MessageBox.Show(product.ProductName + Strings.Added);

            LoadPoints();
        }
        private void btnFreeDrink_Click(object sender, EventArgs e)
        {
            RedeemReward(25, "Free Drink Reward");
        }

        private void btnFreeDessert_Click(object sender, EventArgs e)
        {
            RedeemReward(50, "Free Dessert Reward");
        }

        private void btnFreeSandwich_Click(object sender, EventArgs e)
        {
            RedeemReward(100, "Free Sandwich Reward");
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
