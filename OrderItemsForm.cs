using SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    public partial class OrderItemsForm : Form
    {
        private int orderId;
        public OrderItemsForm(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
   
            LoadOrderItems();

        }
       

        private void LoadOrderItems()
        {
            string connectionString = Properties.Settings.Default.SweatBeanDBConnectionString;

            string query = @" 
        SELECT 
            p.ProductName AS Product,
            ISNULL(s.SizeName, 'N/A') AS Size,
            oi.Quantity,
            oi.LineTotal AS Total,
            ISNULL(oi.SpecialInstructions, '') AS SpecialInstructions
        FROM OrderItems oi
        INNER JOIN Products p ON oi.ProductId = p.ProductId
        LEFT JOIN Sizes s ON oi.SizeId = s.SizeId
        WHERE oi.OrderId = @OrderId;
    ";
            //LINQ doesnt want to work for some reason so here we are

            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                adapter.Fill(table);
            }

            dgvOrderItems.DataSource = table;

            if (table.Rows.Count == 0)
            {
                dgvOrderItems.Visible = false;
                lblNoItems.Visible = true;
                lblNoItems.Text = Strings.NoItems;
            }
            else
            {
                dgvOrderItems.Visible = true;
                lblNoItems.Visible = false;
            }

        }


        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
