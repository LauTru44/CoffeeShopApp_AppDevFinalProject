namespace SweetBeanHomeScreen
{
    partial class CartRendering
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartRendering));
            this.cartLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cartItemsListView = new System.Windows.Forms.ListView();
            this.orderLabel = new System.Windows.Forms.Label();
            this.deliveryRadioButton = new System.Windows.Forms.RadioButton();
            this.pickUpRadioButton = new System.Windows.Forms.RadioButton();
            this.taxLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.totalDisplayLabel = new System.Windows.Forms.Label();
            this.gstLabel = new System.Windows.Forms.Label();
            this.qstLabel = new System.Windows.Forms.Label();
            this.feeLabel = new System.Windows.Forms.Label();
            this.removeButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cartLabel
            // 
            resources.ApplyResources(this.cartLabel, "cartLabel");
            this.cartLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cartLabel.Name = "cartLabel";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.cartItemsListView);
            this.panel1.Name = "panel1";
            // 
            // cartItemsListView
            // 
            resources.ApplyResources(this.cartItemsListView, "cartItemsListView");
            this.cartItemsListView.BackColor = System.Drawing.Color.MistyRose;
            this.cartItemsListView.FullRowSelect = true;
            this.cartItemsListView.GridLines = true;
            this.cartItemsListView.HideSelection = false;
            this.cartItemsListView.Name = "cartItemsListView";
            this.cartItemsListView.UseCompatibleStateImageBehavior = false;
            this.cartItemsListView.View = System.Windows.Forms.View.Details;
            // 
            // orderLabel
            // 
            resources.ApplyResources(this.orderLabel, "orderLabel");
            this.orderLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.orderLabel.Name = "orderLabel";
            // 
            // deliveryRadioButton
            // 
            resources.ApplyResources(this.deliveryRadioButton, "deliveryRadioButton");
            this.deliveryRadioButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.deliveryRadioButton.Name = "deliveryRadioButton";
            this.deliveryRadioButton.TabStop = true;
            this.deliveryRadioButton.UseVisualStyleBackColor = true;
            this.deliveryRadioButton.CheckedChanged += new System.EventHandler(this.deliveryRadioButton_CheckedChanged);
            // 
            // pickUpRadioButton
            // 
            resources.ApplyResources(this.pickUpRadioButton, "pickUpRadioButton");
            this.pickUpRadioButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pickUpRadioButton.Name = "pickUpRadioButton";
            this.pickUpRadioButton.TabStop = true;
            this.pickUpRadioButton.UseVisualStyleBackColor = true;
            // 
            // taxLabel
            // 
            resources.ApplyResources(this.taxLabel, "taxLabel");
            this.taxLabel.Name = "taxLabel";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // totalLabel
            // 
            resources.ApplyResources(this.totalLabel, "totalLabel");
            this.totalLabel.Name = "totalLabel";
            // 
            // totalDisplayLabel
            // 
            resources.ApplyResources(this.totalDisplayLabel, "totalDisplayLabel");
            this.totalDisplayLabel.Name = "totalDisplayLabel";
            // 
            // gstLabel
            // 
            resources.ApplyResources(this.gstLabel, "gstLabel");
            this.gstLabel.Name = "gstLabel";
            // 
            // qstLabel
            // 
            resources.ApplyResources(this.qstLabel, "qstLabel");
            this.qstLabel.Name = "qstLabel";
            // 
            // feeLabel
            // 
            resources.ApplyResources(this.feeLabel, "feeLabel");
            this.feeLabel.Name = "feeLabel";
            // 
            // removeButton
            // 
            resources.ApplyResources(this.removeButton, "removeButton");
            this.removeButton.Name = "removeButton";
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Click += new System.EventHandler(this.removeButton_Click);
            // 
            // CartRendering
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.feeLabel);
            this.Controls.Add(this.qstLabel);
            this.Controls.Add(this.gstLabel);
            this.Controls.Add(this.totalDisplayLabel);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.taxLabel);
            this.Controls.Add(this.pickUpRadioButton);
            this.Controls.Add(this.deliveryRadioButton);
            this.Controls.Add(this.orderLabel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cartLabel);
            this.Name = "CartRendering";
            this.Load += new System.EventHandler(this.CartRendering_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label cartLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label orderLabel;
        private System.Windows.Forms.RadioButton deliveryRadioButton;
        private System.Windows.Forms.RadioButton pickUpRadioButton;
        private System.Windows.Forms.Label taxLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView cartItemsListView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label totalDisplayLabel;
        private System.Windows.Forms.Label gstLabel;
        private System.Windows.Forms.Label qstLabel;
        private System.Windows.Forms.Label feeLabel;
        private System.Windows.Forms.Button removeButton;
    }
}
