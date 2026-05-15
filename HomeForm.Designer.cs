namespace SweetBeanHomeScreen
{
    partial class HomeForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.menuPanel = new System.Windows.Forms.Panel();
            this.dessertButton = new System.Windows.Forms.Button();
            this.sandwichButton = new System.Windows.Forms.Button();
            this.coldButton = new System.Windows.Forms.Button();
            this.hotButton = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.sweatBeanDbDataSet = new SweetBeanHomeScreen.SweatBeanDBDataSet1();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productsTableAdapter = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.ProductsTableAdapter();
            this.tableAdapterManager = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.TableAdapterManager();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.logoutButton = new System.Windows.Forms.Button();
            this.clubButton = new System.Windows.Forms.Button();
            this.cartButton = new System.Windows.Forms.Button();
            this.accountButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuPanel
            // 
            resources.ApplyResources(this.menuPanel, "menuPanel");
            this.menuPanel.BackColor = System.Drawing.Color.RosyBrown;
            this.menuPanel.Controls.Add(this.dessertButton);
            this.menuPanel.Controls.Add(this.sandwichButton);
            this.menuPanel.Controls.Add(this.coldButton);
            this.menuPanel.Controls.Add(this.hotButton);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.TabStop = true;
            // 
            // dessertButton
            // 
            resources.ApplyResources(this.dessertButton, "dessertButton");
            this.dessertButton.BackColor = System.Drawing.Color.RosyBrown;
            this.dessertButton.ForeColor = System.Drawing.Color.SeaShell;
            this.dessertButton.Name = "dessertButton";
            this.dessertButton.UseVisualStyleBackColor = false;
            this.dessertButton.Click += new System.EventHandler(this.DessertButton_Click);
            // 
            // sandwichButton
            // 
            resources.ApplyResources(this.sandwichButton, "sandwichButton");
            this.sandwichButton.BackColor = System.Drawing.Color.RosyBrown;
            this.sandwichButton.ForeColor = System.Drawing.Color.SeaShell;
            this.sandwichButton.Name = "sandwichButton";
            this.sandwichButton.UseVisualStyleBackColor = false;
            this.sandwichButton.Click += new System.EventHandler(this.SandwichButton_Click);
            // 
            // coldButton
            // 
            resources.ApplyResources(this.coldButton, "coldButton");
            this.coldButton.BackColor = System.Drawing.Color.RosyBrown;
            this.coldButton.ForeColor = System.Drawing.Color.SeaShell;
            this.coldButton.Name = "coldButton";
            this.coldButton.UseVisualStyleBackColor = false;
            this.coldButton.Click += new System.EventHandler(this.ColdButton_Click);
            // 
            // hotButton
            // 
            resources.ApplyResources(this.hotButton, "hotButton");
            this.hotButton.BackColor = System.Drawing.Color.RosyBrown;
            this.hotButton.ForeColor = System.Drawing.Color.SeaShell;
            this.hotButton.Name = "hotButton";
            this.hotButton.UseVisualStyleBackColor = false;
            this.hotButton.Click += new System.EventHandler(this.HotButton_Click);
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // sweatBeanDbDataSet
            // 
            this.sweatBeanDbDataSet.DataSetName = "SweatBeanDbDataSet";
            this.sweatBeanDbDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.sweatBeanDbDataSet;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CustomersTableAdapter = null;
            this.tableAdapterManager.LoyaltyAccountsTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.SizesTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // richTextBox1
            // 
            resources.ApplyResources(this.richTextBox1, "richTextBox1");
            this.richTextBox1.BackColor = System.Drawing.Color.SeaShell;
            this.richTextBox1.Name = "richTextBox1";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // logoutButton
            // 
            resources.ApplyResources(this.logoutButton, "logoutButton");
            this.logoutButton.BackColor = System.Drawing.Color.RosyBrown;
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // clubButton
            // 
            resources.ApplyResources(this.clubButton, "clubButton");
            this.clubButton.BackColor = System.Drawing.Color.RosyBrown;
            this.clubButton.Name = "clubButton";
            this.clubButton.UseVisualStyleBackColor = false;
            this.clubButton.Click += new System.EventHandler(this.clubButton_Click);
            // 
            // cartButton
            // 
            resources.ApplyResources(this.cartButton, "cartButton");
            this.cartButton.Image = global::SweetBeanHomeScreen.Properties.Resources.cart1;
            this.cartButton.Name = "cartButton";
            this.cartButton.UseVisualStyleBackColor = true;
            this.cartButton.Click += new System.EventHandler(this.cartButton_Click);
            // 
            // accountButton
            // 
            resources.ApplyResources(this.accountButton, "accountButton");
            this.accountButton.Image = global::SweetBeanHomeScreen.Properties.Resources.account;
            this.accountButton.Name = "accountButton";
            this.accountButton.UseVisualStyleBackColor = true;
            this.accountButton.Click += new System.EventHandler(this.accountButton_Click);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.BackColor = System.Drawing.Color.SeaShell;
            this.pictureBox1.Image = global::SweetBeanHomeScreen.Properties.Resources.CoffeShopLogo;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // HomeForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.logoutButton);
            this.Controls.Add(this.cartButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.clubButton);
            this.Controls.Add(this.accountButton);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.menuPanel);
            this.Name = "HomeForm";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.menuPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel menuPanel;
        private System.Windows.Forms.Button dessertButton;
        private System.Windows.Forms.Button sandwichButton;
        private System.Windows.Forms.Button coldButton;
        private System.Windows.Forms.Button hotButton;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private SweatBeanDBDataSet1 sweatBeanDbDataSet;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private SweatBeanDBDataSet1TableAdapters.ProductsTableAdapter productsTableAdapter;
        private SweatBeanDBDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button accountButton;
        private System.Windows.Forms.Button cartButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button clubButton;
    }
}


