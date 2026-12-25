namespace ProductManagerApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlKpiProducts;
        private System.Windows.Forms.Panel pnlKpiProductsAccent;
        private System.Windows.Forms.Label lblKpiProductsTitle;
        private System.Windows.Forms.Label lblKpiProductsVal;
        private System.Windows.Forms.Panel pnlKpiUnits;
        private System.Windows.Forms.Panel pnlKpiUnitsAccent;
        private System.Windows.Forms.Label lblKpiUnitsTitle;
        private System.Windows.Forms.Label lblKpiUnitsVal;
        private System.Windows.Forms.Panel pnlKpiValue;
        private System.Windows.Forms.Panel pnlKpiValueAccent;
        private System.Windows.Forms.Label lblKpiValueTitle;
        private System.Windows.Forms.Label lblKpiValueVal;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblSelectedInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlKpiProducts = new System.Windows.Forms.Panel();
            this.pnlKpiProductsAccent = new System.Windows.Forms.Panel();
            this.lblKpiProductsTitle = new System.Windows.Forms.Label();
            this.lblKpiProductsVal = new System.Windows.Forms.Label();
            this.pnlKpiUnits = new System.Windows.Forms.Panel();
            this.pnlKpiUnitsAccent = new System.Windows.Forms.Panel();
            this.lblKpiUnitsTitle = new System.Windows.Forms.Label();
            this.lblKpiUnitsVal = new System.Windows.Forms.Label();
            this.pnlKpiValue = new System.Windows.Forms.Panel();
            this.pnlKpiValueAccent = new System.Windows.Forms.Panel();
            this.lblKpiValueTitle = new System.Windows.Forms.Label();
            this.lblKpiValueVal = new System.Windows.Forms.Label();
            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblSelectedInfo = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlKpiProducts.SuspendLayout();
            this.pnlKpiUnits.SuspendLayout();
            this.pnlKpiValue.SuspendLayout();
            this.pnlFormCard.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Controls.Add(this.lblSubHeader);
            this.pnlTop.Controls.Add(this.lblHeader);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1020, 68);
            this.pnlTop.TabIndex = 0;

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(24, 13);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(173, 28);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Product Manager";

            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubHeader.Location = new System.Drawing.Point(26, 42);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Size = new System.Drawing.Size(145, 15);
            this.lblSubHeader.TabIndex = 1;
            this.lblSubHeader.Text = "Inventory CRUD Dashboard";

            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblWelcome.Location = new System.Drawing.Point(650, 24);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(240, 20);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "User";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(906, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 32);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.pnlKpiProducts.BackColor = System.Drawing.Color.White;
            this.pnlKpiProducts.Controls.Add(this.lblKpiProductsVal);
            this.pnlKpiProducts.Controls.Add(this.lblKpiProductsTitle);
            this.pnlKpiProducts.Controls.Add(this.pnlKpiProductsAccent);
            this.pnlKpiProducts.Location = new System.Drawing.Point(24, 86);
            this.pnlKpiProducts.Name = "pnlKpiProducts";
            this.pnlKpiProducts.Size = new System.Drawing.Size(312, 74);
            this.pnlKpiProducts.TabIndex = 1;

            this.pnlKpiProductsAccent.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlKpiProductsAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKpiProductsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiProductsAccent.Name = "pnlKpiProductsAccent";
            this.pnlKpiProductsAccent.Size = new System.Drawing.Size(6, 74);
            this.pnlKpiProductsAccent.TabIndex = 0;

            this.lblKpiProductsTitle.AutoSize = true;
            this.lblKpiProductsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiProductsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiProductsTitle.Location = new System.Drawing.Point(20, 14);
            this.lblKpiProductsTitle.Name = "lblKpiProductsTitle";
            this.lblKpiProductsTitle.Size = new System.Drawing.Size(102, 15);
            this.lblKpiProductsTitle.TabIndex = 1;
            this.lblKpiProductsTitle.Text = "TOTAL PRODUCTS";

            this.lblKpiProductsVal.AutoSize = true;
            this.lblKpiProductsVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiProductsVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiProductsVal.Location = new System.Drawing.Point(18, 32);
            this.lblKpiProductsVal.Name = "lblKpiProductsVal";
            this.lblKpiProductsVal.Size = new System.Drawing.Size(28, 32);
            this.lblKpiProductsVal.TabIndex = 2;
            this.lblKpiProductsVal.Text = "0";

            this.pnlKpiUnits.BackColor = System.Drawing.Color.White;
            this.pnlKpiUnits.Controls.Add(this.lblKpiUnitsVal);
            this.pnlKpiUnits.Controls.Add(this.lblKpiUnitsTitle);
            this.pnlKpiUnits.Controls.Add(this.pnlKpiUnitsAccent);
            this.pnlKpiUnits.Location = new System.Drawing.Point(354, 86);
            this.pnlKpiUnits.Name = "pnlKpiUnits";
            this.pnlKpiUnits.Size = new System.Drawing.Size(312, 74);
            this.pnlKpiUnits.TabIndex = 2;

            this.pnlKpiUnitsAccent.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.pnlKpiUnitsAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKpiUnitsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiUnitsAccent.Name = "pnlKpiUnitsAccent";
            this.pnlKpiUnitsAccent.Size = new System.Drawing.Size(6, 74);
            this.pnlKpiUnitsAccent.TabIndex = 0;

            this.lblKpiUnitsTitle.AutoSize = true;
            this.lblKpiUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiUnitsTitle.Location = new System.Drawing.Point(20, 14);
            this.lblKpiUnitsTitle.Name = "lblKpiUnitsTitle";
            this.lblKpiUnitsTitle.Size = new System.Drawing.Size(96, 15);
            this.lblKpiUnitsTitle.TabIndex = 1;
            this.lblKpiUnitsTitle.Text = "UNITS IN STOCK";

            this.lblKpiUnitsVal.AutoSize = true;
            this.lblKpiUnitsVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiUnitsVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiUnitsVal.Location = new System.Drawing.Point(18, 32);
            this.lblKpiUnitsVal.Name = "lblKpiUnitsVal";
            this.lblKpiUnitsVal.Size = new System.Drawing.Size(28, 32);
            this.lblKpiUnitsVal.TabIndex = 2;
            this.lblKpiUnitsVal.Text = "0";

            this.pnlKpiValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKpiValue.BackColor = System.Drawing.Color.White;
            this.pnlKpiValue.Controls.Add(this.lblKpiValueVal);
            this.pnlKpiValue.Controls.Add(this.lblKpiValueTitle);
            this.pnlKpiValue.Controls.Add(this.pnlKpiValueAccent);
            this.pnlKpiValue.Location = new System.Drawing.Point(684, 86);
            this.pnlKpiValue.Name = "pnlKpiValue";
            this.pnlKpiValue.Size = new System.Drawing.Size(312, 74);
            this.pnlKpiValue.TabIndex = 3;

            this.pnlKpiValueAccent.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlKpiValueAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKpiValueAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiValueAccent.Name = "pnlKpiValueAccent";
            this.pnlKpiValueAccent.Size = new System.Drawing.Size(6, 74);
            this.pnlKpiValueAccent.TabIndex = 0;

            this.lblKpiValueTitle.AutoSize = true;
            this.lblKpiValueTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiValueTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiValueTitle.Location = new System.Drawing.Point(20, 14);
            this.lblKpiValueTitle.Name = "lblKpiValueTitle";
            this.lblKpiValueTitle.Size = new System.Drawing.Size(113, 15);
            this.lblKpiValueTitle.TabIndex = 1;
            this.lblKpiValueTitle.Text = "INVENTORY VALUE";

            this.lblKpiValueVal.AutoSize = true;
            this.lblKpiValueVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiValueVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiValueVal.Location = new System.Drawing.Point(18, 32);
            this.lblKpiValueVal.Name = "lblKpiValueVal";
            this.lblKpiValueVal.Size = new System.Drawing.Size(79, 32);
            this.lblKpiValueVal.TabIndex = 2;
            this.lblKpiValueVal.Text = "BDT 0";

            this.pnlFormCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.Controls.Add(this.btnClear);
            this.pnlFormCard.Controls.Add(this.btnDelete);
            this.pnlFormCard.Controls.Add(this.btnUpdate);
            this.pnlFormCard.Controls.Add(this.btnAdd);
            this.pnlFormCard.Controls.Add(this.txtQuantity);
            this.pnlFormCard.Controls.Add(this.lblQuantity);
            this.pnlFormCard.Controls.Add(this.txtPrice);
            this.pnlFormCard.Controls.Add(this.lblPrice);
            this.pnlFormCard.Controls.Add(this.cmbCategory);
            this.pnlFormCard.Controls.Add(this.lblCategory);
            this.pnlFormCard.Controls.Add(this.txtProductName);
            this.pnlFormCard.Controls.Add(this.lblName);
            this.pnlFormCard.Controls.Add(this.lblSelectedInfo);
            this.pnlFormCard.Controls.Add(this.lblCardTitle);
            this.pnlFormCard.Location = new System.Drawing.Point(24, 178);
            this.pnlFormCard.Name = "pnlFormCard";
            this.pnlFormCard.Size = new System.Drawing.Size(286, 408);
            this.pnlFormCard.TabIndex = 4;

            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCardTitle.Location = new System.Drawing.Point(18, 18);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(119, 21);
            this.lblCardTitle.TabIndex = 0;
            this.lblCardTitle.Text = "Product Details";

            this.lblSelectedInfo.AutoSize = true;
            this.lblSelectedInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSelectedInfo.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblSelectedInfo.Location = new System.Drawing.Point(20, 42);
            this.lblSelectedInfo.Name = "lblSelectedInfo";
            this.lblSelectedInfo.Size = new System.Drawing.Size(91, 15);
            this.lblSelectedInfo.TabIndex = 1;
            this.lblSelectedInfo.Text = "No row selected";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblName.Location = new System.Drawing.Point(19, 72);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(87, 15);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Product Name";

            this.txtProductName.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductName.Location = new System.Drawing.Point(20, 91);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(246, 25);
            this.txtProductName.TabIndex = 3;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCategory.Location = new System.Drawing.Point(19, 128);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(57, 15);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Category";

            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.Items.AddRange(new object[] {
                "Electronics",
                "Stationery",
                "Accessories",
                "Lifestyle",
                "Home Office",
                "Other"
            });
            this.cmbCategory.Location = new System.Drawing.Point(20, 147);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(246, 25);
            this.cmbCategory.TabIndex = 5;

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPrice.Location = new System.Drawing.Point(19, 184);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(65, 15);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "Price (BDT)";

            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrice.Location = new System.Drawing.Point(20, 203);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(246, 25);
            this.txtPrice.TabIndex = 7;

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblQuantity.Location = new System.Drawing.Point(19, 240);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(55, 15);
            this.lblQuantity.TabIndex = 8;
            this.lblQuantity.Text = "Quantity";

            this.txtQuantity.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQuantity.Location = new System.Drawing.Point(20, 259);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(246, 25);
            this.txtQuantity.TabIndex = 9;

            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 304);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(118, 38);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "+ Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(148, 304);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(118, 38);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(20, 352);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(118, 38);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnClear.Location = new System.Drawing.Point(148, 352);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(118, 38);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.pnlGridCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridCard.BackColor = System.Drawing.Color.White;
            this.pnlGridCard.Controls.Add(this.lblCount);
            this.pnlGridCard.Controls.Add(this.dgvProducts);
            this.pnlGridCard.Controls.Add(this.btnReset);
            this.pnlGridCard.Controls.Add(this.btnSearch);
            this.pnlGridCard.Controls.Add(this.txtSearch);
            this.pnlGridCard.Location = new System.Drawing.Point(328, 178);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Size = new System.Drawing.Size(668, 408);
            this.pnlGridCard.TabIndex = 5;

            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(18, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(446, 25);
            this.txtSearch.TabIndex = 0;

            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(474, 16);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(84, 30);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnReset.Location = new System.Drawing.Point(566, 16);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(84, 30);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Show All";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.Location = new System.Drawing.Point(18, 60);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(632, 310);
            this.dgvProducts.TabIndex = 3;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Location = new System.Drawing.Point(18, 380);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(113, 15);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "Showing 0 record(s)";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1020, 610);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlFormCard);
            this.Controls.Add(this.pnlKpiValue);
            this.Controls.Add(this.pnlKpiUnits);
            this.Controls.Add(this.pnlKpiProducts);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(960, 580);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Manager - CRUD Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlKpiProducts.ResumeLayout(false);
            this.pnlKpiProducts.PerformLayout();
            this.pnlKpiUnits.ResumeLayout(false);
            this.pnlKpiUnits.PerformLayout();
            this.pnlKpiValue.ResumeLayout(false);
            this.pnlKpiValue.PerformLayout();
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
