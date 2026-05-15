namespace SweetBeanHomeScreen
{
    partial class CustomizationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomizationForm));
            this.addOnLabel = new System.Windows.Forms.Label();
            this.sizeGroupBox = new System.Windows.Forms.GroupBox();
            this.smallPriceLabel = new System.Windows.Forms.Label();
            this.largePriceLabel = new System.Windows.Forms.Label();
            this.mediumPriceLabel = new System.Windows.Forms.Label();
            this.largeRadioButton = new System.Windows.Forms.RadioButton();
            this.mediumRadioButton = new System.Windows.Forms.RadioButton();
            this.smallRadioButton = new System.Windows.Forms.RadioButton();
            this.extrasGroupBox = new System.Windows.Forms.GroupBox();
            this.sweetCheckBox = new System.Windows.Forms.CheckBox();
            this.vanilleCheckBox = new System.Windows.Forms.CheckBox();
            this.chocCheckBox = new System.Windows.Forms.CheckBox();
            this.milkCheckBox = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.checkoutButton = new System.Windows.Forms.Button();
            this.sweatBeanDbDataSet = new SweetBeanHomeScreen.SweatBeanDBDataSet1();
            this.sizesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sizesTableAdapter = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.SizesTableAdapter();
            this.tableAdapterManager = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.TableAdapterManager();
            this.productsTableAdapter1 = new SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.ProductsTableAdapter();
            this.itemBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sizeGroupBox.SuspendLayout();
            this.extrasGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // addOnLabel
            // 
            resources.ApplyResources(this.addOnLabel, "addOnLabel");
            this.addOnLabel.Name = "addOnLabel";
            // 
            // sizeGroupBox
            // 
            resources.ApplyResources(this.sizeGroupBox, "sizeGroupBox");
            this.sizeGroupBox.Controls.Add(this.smallPriceLabel);
            this.sizeGroupBox.Controls.Add(this.largePriceLabel);
            this.sizeGroupBox.Controls.Add(this.mediumPriceLabel);
            this.sizeGroupBox.Controls.Add(this.largeRadioButton);
            this.sizeGroupBox.Controls.Add(this.mediumRadioButton);
            this.sizeGroupBox.Controls.Add(this.smallRadioButton);
            this.sizeGroupBox.Name = "sizeGroupBox";
            this.sizeGroupBox.TabStop = false;
            // 
            // smallPriceLabel
            // 
            resources.ApplyResources(this.smallPriceLabel, "smallPriceLabel");
            this.smallPriceLabel.Name = "smallPriceLabel";
            // 
            // largePriceLabel
            // 
            resources.ApplyResources(this.largePriceLabel, "largePriceLabel");
            this.largePriceLabel.Name = "largePriceLabel";
            // 
            // mediumPriceLabel
            // 
            resources.ApplyResources(this.mediumPriceLabel, "mediumPriceLabel");
            this.mediumPriceLabel.Name = "mediumPriceLabel";
            // 
            // largeRadioButton
            // 
            resources.ApplyResources(this.largeRadioButton, "largeRadioButton");
            this.largeRadioButton.Name = "largeRadioButton";
            this.largeRadioButton.TabStop = true;
            this.largeRadioButton.UseVisualStyleBackColor = true;
            // 
            // mediumRadioButton
            // 
            resources.ApplyResources(this.mediumRadioButton, "mediumRadioButton");
            this.mediumRadioButton.BackColor = System.Drawing.Color.MistyRose;
            this.mediumRadioButton.Name = "mediumRadioButton";
            this.mediumRadioButton.TabStop = true;
            this.mediumRadioButton.UseVisualStyleBackColor = false;
            // 
            // smallRadioButton
            // 
            resources.ApplyResources(this.smallRadioButton, "smallRadioButton");
            this.smallRadioButton.Name = "smallRadioButton";
            this.smallRadioButton.TabStop = true;
            this.smallRadioButton.UseVisualStyleBackColor = true;
            // 
            // extrasGroupBox
            // 
            resources.ApplyResources(this.extrasGroupBox, "extrasGroupBox");
            this.extrasGroupBox.Controls.Add(this.label4);
            this.extrasGroupBox.Controls.Add(this.sweetCheckBox);
            this.extrasGroupBox.Controls.Add(this.vanilleCheckBox);
            this.extrasGroupBox.Controls.Add(this.chocCheckBox);
            this.extrasGroupBox.Controls.Add(this.milkCheckBox);
            this.extrasGroupBox.Controls.Add(this.label3);
            this.extrasGroupBox.Controls.Add(this.label2);
            this.extrasGroupBox.Controls.Add(this.label1);
            this.extrasGroupBox.Name = "extrasGroupBox";
            this.extrasGroupBox.TabStop = false;
            // 
            // sweetCheckBox
            // 
            resources.ApplyResources(this.sweetCheckBox, "sweetCheckBox");
            this.sweetCheckBox.Name = "sweetCheckBox";
            this.sweetCheckBox.UseVisualStyleBackColor = true;
            // 
            // vanilleCheckBox
            // 
            resources.ApplyResources(this.vanilleCheckBox, "vanilleCheckBox");
            this.vanilleCheckBox.Name = "vanilleCheckBox";
            this.vanilleCheckBox.UseVisualStyleBackColor = true;
            // 
            // chocCheckBox
            // 
            resources.ApplyResources(this.chocCheckBox, "chocCheckBox");
            this.chocCheckBox.Name = "chocCheckBox";
            this.chocCheckBox.UseVisualStyleBackColor = true;
            // 
            // milkCheckBox
            // 
            resources.ApplyResources(this.milkCheckBox, "milkCheckBox");
            this.milkCheckBox.Name = "milkCheckBox";
            this.milkCheckBox.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // checkoutButton
            // 
            resources.ApplyResources(this.checkoutButton, "checkoutButton");
            this.checkoutButton.BackColor = System.Drawing.Color.RosyBrown;
            this.checkoutButton.Name = "checkoutButton";
            this.checkoutButton.UseVisualStyleBackColor = false;
            this.checkoutButton.Click += new System.EventHandler(this.checkoutButton_Click);
            // 
            // sweatBeanDbDataSet
            // 
            this.sweatBeanDbDataSet.DataSetName = "SweatBeanDbDataSet";
            this.sweatBeanDbDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sizesBindingSource
            // 
            this.sizesBindingSource.DataMember = "Sizes";
            this.sizesBindingSource.DataSource = this.sweatBeanDbDataSet;
            // 
            // sizesTableAdapter
            // 
            this.sizesTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CustomersTableAdapter = null;
            this.tableAdapterManager.LoyaltyAccountsTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.ProductsTableAdapter = null;
            this.tableAdapterManager.SizesTableAdapter = this.sizesTableAdapter;
            this.tableAdapterManager.UpdateOrder = SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productsTableAdapter1
            // 
            this.productsTableAdapter1.ClearBeforeFill = true;
            // 
            // itemBindingSource
            // 
            this.itemBindingSource.AllowNew = false;
            this.itemBindingSource.DataMember = "Products";
            this.itemBindingSource.DataSource = this.sweatBeanDbDataSet;
            // 
            // CustomizationForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.checkoutButton);
            this.Controls.Add(this.extrasGroupBox);
            this.Controls.Add(this.sizeGroupBox);
            this.Controls.Add(this.addOnLabel);
            this.Name = "CustomizationForm";
            this.Load += new System.EventHandler(this.CustomizationForm_Load);
            this.sizeGroupBox.ResumeLayout(false);
            this.sizeGroupBox.PerformLayout();
            this.extrasGroupBox.ResumeLayout(false);
            this.extrasGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sweatBeanDbDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label addOnLabel;
        private System.Windows.Forms.GroupBox sizeGroupBox;
        private System.Windows.Forms.Label largePriceLabel;
        private System.Windows.Forms.Label mediumPriceLabel;
        private System.Windows.Forms.RadioButton largeRadioButton;
        private System.Windows.Forms.RadioButton mediumRadioButton;
        private System.Windows.Forms.RadioButton smallRadioButton;
        private System.Windows.Forms.GroupBox extrasGroupBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button checkoutButton;
        private System.Windows.Forms.Label smallPriceLabel;
        private SweetBeanHomeScreen.SweatBeanDBDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private SweatBeanDBDataSet1 sweatBeanDbDataSet;
        private System.Windows.Forms.BindingSource sizesBindingSource;
        private SweatBeanDBDataSet1TableAdapters.SizesTableAdapter sizesTableAdapter;
        private System.Windows.Forms.CheckBox sweetCheckBox;
        private System.Windows.Forms.CheckBox vanilleCheckBox;
        private System.Windows.Forms.CheckBox chocCheckBox;
        private System.Windows.Forms.CheckBox milkCheckBox;
        private SweatBeanDBDataSet1TableAdapters.ProductsTableAdapter productsTableAdapter1;
        private System.Windows.Forms.BindingSource itemBindingSource;
    }
}