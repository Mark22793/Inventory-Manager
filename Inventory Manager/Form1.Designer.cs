namespace InventoryManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtSKU = new TextBox();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            nudQuantity = new NumericUpDown();
            btnAddProduct = new Button();
            btnUpdateStock = new Button();
            btnRemoveSelected = new Button();
            btnClearAll = new Button();
            chkConfirmDelete = new CheckBox();
            cmbFilterCategory = new ComboBox();
            txtSearch = new TextBox();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            dgInventory = new DataGridView();
            lblTotalQty = new Label();
            lblStatus = new Label();

            colSKU = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).BeginInit();
            SuspendLayout();

            // txtSKU
            txtSKU.Location = new Point(20, 20);
            txtSKU.Size = new Size(200, 23);
            txtSKU.PlaceholderText = "SKU";
            txtSKU.TextChanged += ValidateInputs;

            // txtName
            txtName.Location = new Point(20, 60);
            txtName.Size = new Size(200, 23);
            txtName.PlaceholderText = "Product Name";
            txtName.TextChanged += ValidateInputs;

            // cmbCategory
            cmbCategory.Location = new Point(20, 100);
            cmbCategory.Size = new Size(200, 23);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[]
            { "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbCategory.SelectedIndexChanged += ValidateInputs;

            // nudQuantity
            nudQuantity.Location = new Point(20, 140);
            nudQuantity.Maximum = 100000;
            nudQuantity.ValueChanged += ValidateInputs;

            // btnAddProduct
            btnAddProduct.Location = new Point(20, 180);
            btnAddProduct.Size = new Size(200, 30);
            btnAddProduct.Text = "Add Product";
            btnAddProduct.Click += btnAddProduct_Click;

            // btnUpdateStock
            btnUpdateStock.Location = new Point(20, 220);
            btnUpdateStock.Size = new Size(200, 30);
            btnUpdateStock.Text = "Update Stock";
            btnUpdateStock.Click += btnUpdateStock_Click;

            // btnRemoveSelected
            btnRemoveSelected.Location = new Point(250, 20);
            btnRemoveSelected.Size = new Size(200, 30);
            btnRemoveSelected.Text = "Remove Selected";
            btnRemoveSelected.Click += btnRemoveSelected_Click;

            // btnClearAll
            btnClearAll.Location = new Point(250, 60);
            btnClearAll.Size = new Size(200, 30);
            btnClearAll.Text = "Clear All";
            btnClearAll.Click += btnClearAll_Click;

            // chkConfirmDelete
            chkConfirmDelete.Location = new Point(250, 100);
            chkConfirmDelete.Size = new Size(200, 23);
            chkConfirmDelete.Text = "Confirm before deletion";

            // cmbFilterCategory
            cmbFilterCategory.Location = new Point(250, 140);
            cmbFilterCategory.Size = new Size(200, 23);
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Items.AddRange(new object[]
            { "All", "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbFilterCategory.SelectedIndex = 0;

            // txtSearch
            txtSearch.Location = new Point(250, 180);
            txtSearch.Size = new Size(200, 23);
            txtSearch.PlaceholderText = "Search by SKU/Name...";

            // btnApplyFilter
            btnApplyFilter.Location = new Point(250, 220);
            btnApplyFilter.Size = new Size(95, 30);
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.Click += btnApplyFilter_Click;

            // btnResetFilter
            btnResetFilter.Location = new Point(355, 220);
            btnResetFilter.Size = new Size(95, 30);
            btnResetFilter.Text = "Reset Filter";
            btnResetFilter.Click += btnResetFilter_Click;

            // dgInventory
            dgInventory.Location = new Point(20, 270);
            dgInventory.Size = new Size(600, 250);
            dgInventory.ReadOnly = true;
            dgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgInventory.MultiSelect = false;
            dgInventory.AllowUserToAddRows = false;
            dgInventory.Columns.AddRange(new DataGridViewColumn[]
            { colSKU, colName, colCategory, colQuantity });
            dgInventory.SelectionChanged += dgInventory_SelectionChanged;

            colSKU.HeaderText = "SKU";
            colSKU.Name = "SKU";
            colSKU.Width = 120;

            colName.HeaderText = "Name";
            colName.Name = "Name";
            colName.Width = 150;

            colCategory.HeaderText = "Category";
            colCategory.Name = "Category"; 
            colCategory.Width = 120;

            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "Quantity";
            colQuantity.Width = 80;

            // lblTotalQty
            lblTotalQty.Location = new Point(20, 530);
            lblTotalQty.Size = new Size(200, 25);
            lblTotalQty.Text = "Total Quantity: 0";

            // lblStatus
            lblStatus.Location = new Point(20, 560);
            lblStatus.Size = new Size(600, 25);
            lblStatus.Text = "Ready";

            // Form1
            ClientSize = new Size(650, 600);
            Controls.AddRange(new Control[]
            {
                txtSKU, txtName, cmbCategory, nudQuantity,
                btnAddProduct, btnUpdateStock, btnRemoveSelected, btnClearAll,
                chkConfirmDelete, cmbFilterCategory, txtSearch,
                btnApplyFilter, btnResetFilter, dgInventory,
                lblTotalQty, lblStatus
            });
            Text = "Inventory Manager";

            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSKU;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown nudQuantity;
        private Button btnAddProduct;
        private Button btnUpdateStock;
        private Button btnRemoveSelected;
        private Button btnClearAll;
        private CheckBox chkConfirmDelete;
        private ComboBox cmbFilterCategory;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private DataGridView dgInventory;
        private Label lblTotalQty;
        private Label lblStatus;

        private DataGridViewTextBoxColumn colSKU;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
    }
}
