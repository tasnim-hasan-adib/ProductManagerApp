using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ProductManagerApp
{
    public partial class MainForm : Form
    {
        private readonly LoginForm loginForm;
        private readonly string userRole;
        private int selectedId = -1;
        private bool loggingOut = false;

        private bool IsAdmin
        {
            get { return string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase); }
        }

        public MainForm(string userFullName, string userRole, LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            this.userRole = userRole;
            lblWelcome.Text = userFullName + " (" + (IsAdmin ? "Admin" : "Staff") + ")";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            StyleGrid();
            ApplyRolePermissions();
            LoadProducts();
        }

        private void ApplyRolePermissions()
        {
            if (IsAdmin)
            {
                lblSubHeader.Text = "Admin Panel  •  Full CRUD Access";
                lblCardTitle.Text = "Manage Product";
                lblSelectedInfo.Text = "No row selected";
                lblSelectedInfo.ForeColor = Color.FromArgb(79, 70, 229);

                txtProductName.ReadOnly = false;
                cmbCategory.Enabled = true;
                txtPrice.ReadOnly = false;
                txtQuantity.ReadOnly = false;

                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnUpdate.Text = "Update";
                btnAdd.BackColor = Color.FromArgb(5, 150, 105);
                btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
                btnDelete.BackColor = Color.FromArgb(220, 38, 38);
                btnAdd.ForeColor = Color.White;
                btnUpdate.ForeColor = Color.White;
                btnDelete.ForeColor = Color.White;

                lblKpiValueTitle.Text = "INVENTORY VALUE";
            }
            else
            {
                // Staff role: can view/search everything and update stock quantity only
                lblSubHeader.Text = "Staff Mode  •  Stock Count & Search";
                lblCardTitle.Text = "Update Stock Quantity";
                lblSelectedInfo.Text = "Select a product to adjust stock";
                lblSelectedInfo.ForeColor = Color.FromArgb(37, 99, 235);

                txtProductName.ReadOnly = true;
                cmbCategory.Enabled = false;
                txtPrice.ReadOnly = true;
                txtQuantity.ReadOnly = false;

                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = false;
                btnUpdate.Text = "Update Stock";
                btnAdd.BackColor = Color.FromArgb(203, 213, 225);
                btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
                btnDelete.BackColor = Color.FromArgb(203, 213, 225);
                btnAdd.ForeColor = Color.FromArgb(100, 116, 139);
                btnUpdate.ForeColor = Color.White;
                btnDelete.ForeColor = Color.FromArgb(100, 116, 139);

                lblKpiValueTitle.Text = "CATEGORIES";
            }
        }

        private void StyleGrid()
        {
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.GridColor = Color.FromArgb(226, 232, 240);
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvProducts.RowTemplate.Height = 35;
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 27, 75);
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void LoadProducts(string searchText = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnStr))
                {
                    string query;
                    if (string.IsNullOrWhiteSpace(searchText))
                    {
                        query = "SELECT ProductId, ProductName, Category, Price, Quantity, DateAdded FROM Products ORDER BY ProductId DESC";
                    }
                    else
                    {
                        query = @"SELECT ProductId, ProductName, Category, Price, Quantity, DateAdded
                                  FROM Products
                                  WHERE ProductName LIKE @search OR Category LIKE @search
                                  ORDER BY ProductId DESC";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvProducts.DataSource = dt;
                        FormatGridColumns();
                        UpdateSummaryCards(dt);
                    }
                }

                lblCount.Text = "Showing " + dgvProducts.Rows.Count + " record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGridColumns()
        {
            if (dgvProducts.Columns.Contains("ProductId"))
            {
                dgvProducts.Columns["ProductId"].HeaderText = "ID";
                dgvProducts.Columns["ProductId"].FillWeight = 45;
            }
            if (dgvProducts.Columns.Contains("ProductName"))
            {
                dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
                dgvProducts.Columns["ProductName"].FillWeight = 140;
            }
            if (dgvProducts.Columns.Contains("Price"))
            {
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
            }
            if (dgvProducts.Columns.Contains("Quantity"))
            {
                dgvProducts.Columns["Quantity"].HeaderText = "Qty";
                dgvProducts.Columns["Quantity"].FillWeight = 55;
            }
            if (dgvProducts.Columns.Contains("DateAdded"))
            {
                dgvProducts.Columns["DateAdded"].HeaderText = "Added";
                dgvProducts.Columns["DateAdded"].DefaultCellStyle.Format = "dd MMM yyyy";
                dgvProducts.Columns["DateAdded"].FillWeight = 85;
            }
        }

        private void UpdateSummaryCards(DataTable dt)
        {
            int totalProducts = dt.Rows.Count;
            int totalUnits = 0;
            decimal totalValue = 0;
            HashSet<string> categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                int qty = Convert.ToInt32(row["Quantity"]);
                string cat = row["Category"].ToString().Trim();
                totalUnits += qty;
                totalValue += price * qty;
                if (!string.IsNullOrEmpty(cat))
                    categories.Add(cat);
            }

            lblKpiProductsVal.Text = totalProducts.ToString("N0");
            lblKpiUnitsVal.Text = totalUnits.ToString("N0");
            lblKpiValueVal.Text = IsAdmin ? ("BDT " + totalValue.ToString("N0")) : categories.Count.ToString("N0");
        }

        private bool TryReadInputs(out string name, out string category, out decimal price, out int qty)
        {
            name = txtProductName.Text.Trim();
            category = cmbCategory.Text.Trim();
            price = 0;
            qty = 0;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Product name and category cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                MessageBox.Show("Enter a valid positive price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out qty) || qty < 0)
            {
                MessageBox.Show("Enter a valid whole number quantity (0 or more).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtProductName.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            lblSelectedInfo.Text = IsAdmin ? "No row selected" : "Select a product to adjust stock";
            dgvProducts.ClearSelection();
            if (IsAdmin)
                txtProductName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show("Only Admin accounts can add new products.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadInputs(out string name, out string category, out decimal price, out int qty))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnStr))
                {
                    string query = @"INSERT INTO Products (ProductName, Category, Price, Quantity)
                                     VALUES (@name, @category, @price, @qty)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@category", category);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@qty", qty);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added.", "Created",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add product.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Click a row in the table first to update it.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnStr))
                {
                    if (IsAdmin)
                    {
                        if (!TryReadInputs(out string name, out string category, out decimal price, out int qty))
                            return;

                        string query = @"UPDATE Products
                                         SET ProductName = @name,
                                             Category = @category,
                                             Price = @price,
                                             Quantity = @qty
                                         WHERE ProductId = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@category", category);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@id", selectedId);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Product updated.", "Updated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Staff can only update stock quantity
                        if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty < 0)
                        {
                            MessageBox.Show("Enter a valid whole number quantity (0 or more).", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtQuantity.Focus();
                            return;
                        }

                        string query = "UPDATE Products SET Quantity = @qty WHERE ProductId = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@id", selectedId);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Stock quantity updated.", "Updated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                ClearFields();
                LoadProducts(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update product.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show("Only Admin accounts can delete products.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedId == -1)
            {
                MessageBox.Show("Click a row in the table first to delete it.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete \"" + txtProductName.Text.Trim() + "\" (ID " + selectedId + ")?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnStr))
                {
                    string query = "DELETE FROM Products WHERE ProductId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product deleted.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProducts(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete product.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["ProductId"].Value);
            txtProductName.Text = row.Cells["ProductName"].Value.ToString();
            cmbCategory.Text = row.Cells["Category"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();

            if (IsAdmin)
            {
                lblSelectedInfo.Text = "Editing ID #" + selectedId;
            }
            else
            {
                lblSelectedInfo.Text = "Adjusting stock for ID #" + selectedId;
                txtQuantity.Focus();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            this.Close();
            loginForm.Show();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!loggingOut)
            {
                loginForm.Close();
            }
        }
    }
}