using SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
           
        }

        private void ProductsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(sweatBeanDbDataSet);

        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'sweatBeanDbDataSet.Products' table. You can move, or remove it, as needed.
            this.productsTableAdapter.Fill(this.sweatBeanDbDataSet.Products);

            // TODO: This line of code loads data into the 'productsDataSet.Items' table. You can move, or remove it, as needed.
            this.productsTableAdapter.Fill(sweatBeanDbDataSet.Products);
            clubButton.Visible = !IsRewardsMember(); //if the user is already a rewards member, hide the join button

            if(!IsRewardsMember())
            {
                LoyaltyForm loyalty = new LoyaltyForm();
                loyalty.ShowDialog();

                clubButton.Visible = !IsRewardsMember();
            }

        }

        private void HotButton_Click(object sender, EventArgs e)
        {
            LoadHotDrinks();
        }

        private void LoadHotDrinks()
        {
            flowLayoutPanel1.Controls.Clear();

            productsBindingSource.Filter = "Category = 'Hot Drink'";

            foreach (DataRowView rowView in productsBindingSource)
            {
                string name = rowView["ProductName"].ToString();
                int id = Convert.ToInt32(rowView["ProductId"]);
                string category = rowView["Category"].ToString();
                MenuItem menuItem = new MenuItem(id, category, name, 0.0M);

                menuItem.SetDrinkData(name, GetItemImage(name));
                flowLayoutPanel1.Controls.Add(menuItem);
            }
            
        }

        private void LoadColdDrinks()
        {
            flowLayoutPanel1.Controls.Clear();

            productsBindingSource.Filter = "Category = 'Cold Drink'";

            foreach (DataRowView rowView in productsBindingSource)
            {
                string name = rowView["ProductName"].ToString();
                int id = Convert.ToInt32(rowView["ProductId"]);
                string category = rowView["Category"].ToString();
                MenuItem menuItem = new MenuItem(id, category, name,0.0M);

                menuItem.SetDrinkData(name, GetItemImage(name));
                flowLayoutPanel1.Controls.Add(menuItem);
            }
        }

        private Image GetItemImage(string name)
        {
            switch (name)
            {
                case "Matcha":
                    return Properties.Resources.matcha;

                case "Iced Matcha":
                    return Properties.Resources.iced;

                case "Cold Brew":
                     return Properties.Resources.coldbrew;

                case "Cappuccino":
                    return Properties.Resources.cappuchino;

                case "Hot Chocolate":
                    return Properties.Resources.hotchocolate;

                case "Vanilla Latte":
                    return Properties.Resources.vanilla;

                case "Strawberry Refresher":
                    return Properties.Resources.strawberry;

                case "Croissant":
                    return Properties.Resources.croissant;

                case "Chocolate Croissant":
                    return Properties.Resources.choccrossant;

                case "Blueberry Muffin":
                    return Properties.Resources.muffin;

                case "Cinnamon Roll":
                    return Properties.Resources.cinnamon;

                case "Chocolate Cake":
                    return Properties.Resources.cake;

                case "Cheesecake":
                    return Properties.Resources.cheesecake;

                case "Macarons Box":
                    return Properties.Resources.macaron;

                case "Grilled Cheese":
                    return Properties.Resources.grilledcheese;

                case "Ham & Cheese Sandwich":
                    return Properties.Resources.hamcheese;

                case "Avocado Toast":
                    return Properties.Resources.avocado;

                case "Coffee":
                    return Properties.Resources.coffee;

                case "Iced Latte":
                    return Properties.Resources.icedlatte;
                
                default:
                    return null;
            }
        }

        private void ColdButton_Click(object sender, EventArgs e)
        {
            LoadColdDrinks();
        }

        private void SandwichButton_Click(object sender, EventArgs e)
        {
            LoadSanchwiches(); 
        }

        private void LoadSanchwiches()
        {
            flowLayoutPanel1.Controls.Clear();

            productsBindingSource.Filter = "Category = 'Sandwich'";

            foreach (DataRowView rowView in productsBindingSource)
            {
                string name = rowView["ProductName"].ToString();
                int id = Convert.ToInt32(rowView["ProductId"]);
                string category = rowView["Category"].ToString();
                decimal price = Convert.ToDecimal(rowView["BasePrice"]);
                MenuItem menuItem = new MenuItem(id, category, name, price);

                menuItem.SetOtherData(name, price, GetItemImage(name));
                flowLayoutPanel1.Controls.Add(menuItem);
            }
        }

        private void DessertButton_Click(object sender, EventArgs e)
        {
            LoadDesserts();

        }

        private void LoadDesserts()
        {
            flowLayoutPanel1.Controls.Clear();

            productsBindingSource.Filter = "Category = 'Pastry' OR Category = 'Dessert'";

            foreach (DataRowView rowView in productsBindingSource)
            {
                string name = rowView["ProductName"].ToString();
                int id = Convert.ToInt32(rowView["ProductId"]);
                string category = rowView["Category"].ToString();
                decimal price = Convert.ToDecimal(rowView["BasePrice"]);
                MenuItem menuItem = new MenuItem(id, category, name, price);

                menuItem.SetOtherData(name, price, GetItemImage(name));
                flowLayoutPanel1.Controls.Add(menuItem);
            }
        }

        private void productsBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.productsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.sweatBeanDbDataSet);

        }

        private void cartButton_Click(object sender, EventArgs e)
        {
            CartForm cart = new CartForm();
            cart.Show();
        }

        private void accountButton_Click(object sender, EventArgs e)
        {
            ProfileForm profile = new ProfileForm(this);
            profile.Show();
            this.Hide();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            CurrentUser.UserId = 0;
            LoginForm login = new LoginForm();

            login.Show();
            this.Close();
        }
        private bool IsRewardsMember()
        {
            LoyaltyAccountsTableAdapter adapter = new LoyaltyAccountsTableAdapter();

            return adapter.GetData()
                .Any(l => l.CustomerId == CurrentUser.UserId);
        }

        private void clubButton_Click(object sender, EventArgs e)
        {
            LoyaltyForm loyalty = new LoyaltyForm();
            loyalty.ShowDialog();

            clubButton.Visible = !IsRewardsMember();
        }
       
    }
}


