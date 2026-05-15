namespace SweetBeanHomeScreen
{
    partial class CartForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartForm));
            this.sweatBeanDbDataSet1 = new SweetBeanHomeScreen.SweatBeanDBDataSet1();
            this.ordersTableAdapter1 = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.OrdersTableAdapter();
            this.orderItemsTableAdapter1 = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.OrderItemsTableAdapter();
            this.titleLabel = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.cartRendering1 = new SweetBeanHomeScreen.CartRendering();
            this.orderButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // sweatBeanDbDataSet1
            // 
            this.sweatBeanDbDataSet1.DataSetName = "SweatBeanDbDataSet";
            this.sweatBeanDbDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ordersTableAdapter1
            // 
            this.ordersTableAdapter1.ClearBeforeFill = true;
            // 
            // orderItemsTableAdapter1
            // 
            this.orderItemsTableAdapter1.ClearBeforeFill = true;
            // 
            // titleLabel
            // 
            resources.ApplyResources(this.titleLabel, "titleLabel");
            this.titleLabel.Name = "titleLabel";
            // 
            // richTextBox1
            // 
            resources.ApplyResources(this.richTextBox1, "richTextBox1");
            this.richTextBox1.BackColor = System.Drawing.Color.SeaShell;
            this.richTextBox1.Name = "richTextBox1";
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Controls.Add(this.cartRendering1);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // cartRendering1
            // 
            resources.ApplyResources(this.cartRendering1, "cartRendering1");
            this.cartRendering1.BackColor = System.Drawing.Color.RosyBrown;
            this.cartRendering1.Name = "cartRendering1";
            // 
            // orderButton
            // 
            resources.ApplyResources(this.orderButton, "orderButton");
            this.orderButton.BackColor = System.Drawing.Color.RosyBrown;
            this.orderButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.orderButton.Name = "orderButton";
            this.orderButton.UseVisualStyleBackColor = false;
            this.orderButton.Click += new System.EventHandler(this.orderButton_Click);
            // 
            // backButton
            // 
            resources.ApplyResources(this.backButton, "backButton");
            this.backButton.BackColor = System.Drawing.Color.RosyBrown;
            this.backButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backButton.Name = "backButton";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.BackColor = System.Drawing.Color.SeaShell;
            this.pictureBox1.Image = global::SweetBeanHomeScreen.Properties.Resources.CoffeShopLogo;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // CartForm
            // 
            resources.ApplyResources(this, "$this");
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.orderButton);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.richTextBox1);
            this.Name = "CartForm";
            this.Load += new System.EventHandler(this.CartForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SweatBeanDBDataSet1 sweatBeanDbDataSet1;
        private SweatBeanDBDataSet1TableAdapters.OrdersTableAdapter ordersTableAdapter1;
        private SweatBeanDBDataSet1TableAdapters.OrderItemsTableAdapter orderItemsTableAdapter1;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private CartRendering cartRendering1;
        private System.Windows.Forms.Button orderButton;
        private System.Windows.Forms.Button backButton;
    }
}