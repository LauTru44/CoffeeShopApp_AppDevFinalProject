using System; 
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    public partial class MenuItem : UserControl
    {
        private int productId;
        private string category;
        private string name;
        private decimal price;
        public MenuItem(int productId, string category, string name, decimal price)
        {
            InitializeComponent();
            this.productId = productId;
            this.category = category;
            this.name = name;
            this.price = price;
        }

        public void SetDrinkData(string name, Image img)
        {
            nameLabel.Text = name;
            priceLabel.Text = Strings.PricesVary;
            itemPictureBox.Image = img;
        }

        public void SetOtherData(string name, decimal price, Image img)
        {
            nameLabel.Text = name;
            priceLabel.Text = price.ToString("C2");
            itemPictureBox.Image = img;
        }

        private void checkoutButton_Click(object sender, EventArgs e)
        {
            if(category == "Hot Drink" || category == "Cold Drink")
            {
                CustomizationForm custom = new CustomizationForm(productId);
                custom.ShowDialog();
            }
            else
            {
                CartItem item = new CartItem
                {
                    ProductID = productId,
                    ProductName = name,
                    BasePrice = price,
                    TotalPrice = price
                };

                var existing = Cart.Items.FirstOrDefault(i =>
                i.ProductID == item.ProductID);

                if (existing != null)
                {
                    existing.Quantity++;
                }

                else
                {
                    Cart.Items.Add(item);
                }

                MessageBox.Show(Strings.ItemAdded);
            }
        }

   
    }
}
