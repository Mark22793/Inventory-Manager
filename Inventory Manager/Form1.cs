using Inventory_Manager.InventoryManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace InventoryManager
{
    public partial class Form1 : Form
    {
        private readonly List<Product> _catalog = new();

        public Form1()
        {
            InitializeComponent();

            btnAddProduct.Enabled = false;
            btnUpdateStock.Enabled = false;
        }

        private void ValidateInputs(object sender, EventArgs e)
        {
            btnAddProduct.Enabled =
                txtSKU.Text.Trim().Length > 0 &&
                txtName.Text.Trim().Length > 0 &&
                cmbCategory.SelectedIndex != -1;

            btnUpdateStock.Enabled = txtSKU.Text.Trim().Length > 0;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (_catalog.Any(x => x.SKU == txtSKU.Text))
            {
                lblStatus.Text = "SKU already exists!";
                return;
            }

            Product p = new Product
            {
                SKU = txtSKU.Text,
                Name = txtName.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                Quantity = (int)nudQuantity.Value
            };

            _catalog.Add(p);
            ClearInputs();
            RenderList();
            UpdateTotals();
            lblStatus.Text = "Product added.";
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            var p = _catalog.FirstOrDefault(x => x.SKU == txtSKU.Text);
            if (p == null)
            {
                lblStatus.Text = "SKU not found.";
                return;
            }

            p.Quantity = (int)nudQuantity.Value;
            RenderList();
            UpdateTotals();
            lblStatus.Text = "Stock updated.";
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No selection.";
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                if (MessageBox.Show("Delete selected?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
            }

            string sku = dgInventory.SelectedRows[0].Cells["SKU"].Value.ToString();
            var item = _catalog.FirstOrDefault(x => x.SKU == sku);

            if (item != null)
                _catalog.Remove(item);

            RenderList();
            UpdateTotals();
            lblStatus.Text = "Removed.";
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_catalog.Count > 0)
            {
                if (MessageBox.Show("Clear ALL?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
            }

            _catalog.Clear();
            RenderList();
            UpdateTotals();
            lblStatus.Text = "All cleared.";
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string category = cmbFilterCategory.SelectedItem.ToString();
            string search = txtSearch.Text.ToLower();

            var filtered = _catalog.Where(p =>
                (category == "All" || p.Category == category) &&
                (p.SKU.ToLower().Contains(search) ||
                 p.Name.ToLower().Contains(search))
            ).ToList();

            RenderList(filtered);
            UpdateTotals(filtered);
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterCategory.SelectedIndex = 0;
            txtSearch.Clear();
            RenderList();
            UpdateTotals();
        }

        private void dgInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0) return;

            var row = dgInventory.SelectedRows[0];
            lblStatus.Text =
                $"{row.Cells["SKU"].Value} | " +
                $"{row.Cells["Name"].Value} | " +
                $"{row.Cells["Category"].Value} | " +
                $"Qty: {row.Cells["Quantity"].Value}";
        }

        private void RenderList(List<Product>? list = null)
        {
            var src = list ?? _catalog;

            dgInventory.Rows.Clear();
            foreach (var p in src)
            {
                dgInventory.Rows.Add(p.SKU, p.Name, p.Category, p.Quantity);
            }
        }

        private void UpdateTotals(List<Product>? list = null)
        {
            var src = list ?? _catalog;
            lblTotalQty.Text = "Total Quantity: " + src.Sum(x => x.Quantity);
        }

        private void ClearInputs()
        {
            txtSKU.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            nudQuantity.Value = 0;
        }
    }
}
