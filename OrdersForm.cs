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
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
            SetupGrid();
            LoadOrders();
        }
        private void SetupGrid()
        {
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadOrders()
        {
            OrdersTableAdapter adapter = new OrdersTableAdapter();

            var orders = adapter.GetOrdersByCustomer(CurrentUser.UserId);
            dgvOrders.DataSource = null;
            dgvOrders.Rows.Clear();
            dgvOrders.DataSource = orders; //Refreshing before displaying the orders 

            dgvOrders.Refresh();

            if (orders.Count == 0)
            {
                dgvOrders.Visible = false;
                lblNoOrders.Visible = true;
                lblNoOrders.Text = Strings.NoOrders;
                btnViewItems.Enabled = false;
            }
            else
            {
                dgvOrders.Visible = true;
                lblNoOrders.Visible = false;
                btnViewItems.Enabled = true;

                HideUnneededColumns();
            }
        }

        private void HideUnneededColumns()
        {
            if (dgvOrders.Columns.Contains("OrderId"))
                dgvOrders.Columns["OrderId"].Visible = false;

            if (dgvOrders.Columns.Contains("CustomerId"))
                dgvOrders.Columns["CustomerId"].Visible = false;

            if (dgvOrders.Columns.Contains("DeliveryFee"))
                dgvOrders.Columns["DeliveryFee"].Visible = false;

            if (dgvOrders.Columns.Contains("Subtotal"))
                dgvOrders.Columns["Subtotal"].Visible = false;
        }

        private void btnViewItems_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show(Strings.SelectOrder);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);

            OrderItemsForm orderItemsForm = new OrderItemsForm(orderId);
            orderItemsForm.Show();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
    }
}
