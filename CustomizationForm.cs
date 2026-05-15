using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    public partial class CustomizationForm : Form
    {
        private int productId;
        HomeForm home;

        public CustomizationForm(int productId)
        {
            InitializeComponent();
            this.productId = productId;
        }

        private void sizesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.sizesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.sweatBeanDbDataSet);

        }

        private void CustomizationForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'sweatBeanDbDataSet.Sizes' table. You can move, or remove it, as needed.
            this.sizesTableAdapter.Fill(this.sweatBeanDbDataSet.Sizes);
            this.productsTableAdapter1.Fill(this.sweatBeanDbDataSet.Products);
            LoadPrices();

        }

        private void LoadPrices()
        {
            foreach(DataRowView rowView in sizesBindingSource)
            {
                string name = rowView["SizeName"].ToString();
                decimal price = Convert.ToDecimal(rowView["Price"]);

                switch(name)
                {
                    case "Small":
                    case "Petit":
                        smallRadioButton.Text = name;
                        smallPriceLabel.Text = price.ToString("C");
                        break;

                    case "Medium":
                    case "Moyen":
                        mediumRadioButton.Text = name;
                        mediumPriceLabel.Text = price.ToString("C");
                        break;

                    case "Large":
                    case "Grand":
                        largeRadioButton.Text = name;
                        largePriceLabel.Text = price.ToString("C");
                        break;
                }

            }
        }

        private void checkoutButton_Click(object sender, EventArgs e)
        {
            var size = GetSize();

            if(size.id == 0)
            {
                MessageBox.Show(Strings.Size, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<string> addOns = GetAddOns(extrasGroupBox);

            decimal addOnTotal = addOns.Count * 0.50M;
            decimal total = size.price + addOnTotal;

            string name = GetName(productId);

            CartItem item = new CartItem
            {
                ProductID = productId,
                ProductName = name,
                SizeId = size.id,
                Size = size.name,
                BasePrice = size.price,
                AddOns = addOns,
                TotalPrice = total
            }; 


            var existing = Cart.Items.FirstOrDefault(i =>
            i.ProductID == item.ProductID &&
            i.SizeId == item.SizeId &&
            i.AddOns.SequenceEqual(item.AddOns));

            if(existing != null)
            {
                existing.Quantity++;
            } 
            
            else
            {
                Cart.Items.Add(item);
            }

            MessageBox.Show(Strings.ItemAdded);
            this.Close();
   
        }

        private (int id, string name, decimal price) GetSize()
        {
            foreach(DataRowView rowView in sizesBindingSource)
            {
                string name = rowView["SizeName"].ToString();
               
                foreach(Control control in sizeGroupBox.Controls)
                {
                    if(control is RadioButton radio && radio.Checked && radio.Text == name)
                    {
                        return (Convert.ToInt32(rowView["SizeId"]),
                               name, Convert.ToDecimal(rowView["Price"]));
                    }
                }
            }
            return (0, null, 0);
        }

        private List<string> GetAddOns(GroupBox groupbox)
        {
            List<string> selected = new List<string>();
            foreach (Control control in groupbox.Controls)
            {
                if (control is CheckBox cBox && cBox.Checked)
                {
                    selected.Add(cBox.Text);
                }
            }

            return selected;
        }

        private string GetName(int productId)
        {
            foreach(DataRowView rowView in itemBindingSource) {
                int id = Convert.ToInt32(rowView["ProductId"]);
                
                if (id == productId)
                {
                    return rowView["ProductName"].ToString();
                }

            }
            return null;
        }
    }
}
