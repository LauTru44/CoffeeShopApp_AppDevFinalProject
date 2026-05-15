namespace SweetBeanHomeScreen
{
    partial class OrdersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrdersForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.lblNoOrders = new System.Windows.Forms.Label();
            this.lblBack = new System.Windows.Forms.Label();
            this.btnViewItems = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.MistyRose;
            this.lblTitle.Name = "lblTitle";
            // 
            // dgvOrders
            // 
            resources.ApplyResources(this.dgvOrders, "dgvOrders");
            this.dgvOrders.BackgroundColor = System.Drawing.Color.RosyBrown;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Name = "dgvOrders";
            // 
            // lblNoOrders
            // 
            resources.ApplyResources(this.lblNoOrders, "lblNoOrders");
            this.lblNoOrders.Name = "lblNoOrders";
            // 
            // lblBack
            // 
            resources.ApplyResources(this.lblBack, "lblBack");
            this.lblBack.Name = "lblBack";
            // 
            // btnViewItems
            // 
            resources.ApplyResources(this.btnViewItems, "btnViewItems");
            this.btnViewItems.BackColor = System.Drawing.Color.RosyBrown;
            this.btnViewItems.Name = "btnViewItems";
            this.btnViewItems.UseVisualStyleBackColor = false;
            this.btnViewItems.Click += new System.EventHandler(this.btnViewItems_Click);
            // 
            // back
            // 
            resources.ApplyResources(this.back, "back");
            this.back.Image = global::SweetBeanHomeScreen.Properties.Resources.account;
            this.back.Name = "back";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // OrdersForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.btnViewItems);
            this.Controls.Add(this.lblBack);
            this.Controls.Add(this.back);
            this.Controls.Add(this.lblNoOrders);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.lblTitle);
            this.Name = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Label lblNoOrders;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Label lblBack;
        private System.Windows.Forms.Button btnViewItems;
    }
}