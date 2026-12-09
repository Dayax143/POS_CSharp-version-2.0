namespace key_luxery1
{
	partial class frmManageSale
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageSale));
			this.lblTitle = new System.Windows.Forms.Label();
			this.grpCustomerInfo = new System.Windows.Forms.GroupBox();
			this.lblCustomerPhoneSearch = new System.Windows.Forms.Label();
			this.txtSearchCustomerPhone = new System.Windows.Forms.TextBox();
			this.btnFindCustomer = new System.Windows.Forms.Button();
			this.lblInvoiceId = new System.Windows.Forms.Label();
			this.txtInvoiceId = new System.Windows.Forms.TextBox();
			this.lblInvoiceNo = new System.Windows.Forms.Label();
			this.txtInvoiceNo = new System.Windows.Forms.TextBox();
			this.txtCustomer_name = new System.Windows.Forms.TextBox();
			this.lblCustomer = new System.Windows.Forms.Label();
			this.lblSaleDate = new System.Windows.Forms.Label();
			this.dtpSaleDate = new System.Windows.Forms.DateTimePicker();
			this.grpItemSelection = new System.Windows.Forms.GroupBox();
			this.lblProduct = new System.Windows.Forms.Label();
			this.txtSearchProduct = new System.Windows.Forms.TextBox();
			this.btnFindProduct = new System.Windows.Forms.Button();
			this.lblQty = new System.Windows.Forms.Label();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.btnAddItem = new System.Windows.Forms.Button();
			this.dgvCart = new System.Windows.Forms.DataGridView();
			this.colProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.grpSummary = new System.Windows.Forms.GroupBox();
			this.lblTax = new System.Windows.Forms.Label();
			this.txtTax = new System.Windows.Forms.TextBox();
			this.lblDiscount = new System.Windows.Forms.Label();
			this.txtDiscount = new System.Windows.Forms.TextBox();
			this.lblPaymentMethod = new System.Windows.Forms.Label();
			this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
			this.lblGrandTotalTitle = new System.Windows.Forms.Label();
			this.lblGrandTotalValue = new System.Windows.Forms.Label();
			this.btnClearCart = new System.Windows.Forms.Button();
			this.btnRemoveItem = new System.Windows.Forms.Button();
			this.btnSaveOnly = new System.Windows.Forms.Button();
			this.btnSaveAndPrint = new System.Windows.Forms.Button();
			this.btnCloseForm = new System.Windows.Forms.Button();
			this.printDocument1 = new System.Drawing.Printing.PrintDocument();
			this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
			this.txtcustomer_id = new System.Windows.Forms.TextBox();
			this.txtProduct_name = new System.Windows.Forms.TextBox();
			this.lblExchangeRateTitle = new System.Windows.Forms.Label();
			this.lblExchangeRateDisplay = new System.Windows.Forms.Label();
			this.cmbCurrencyMode = new System.Windows.Forms.ComboBox();
			this.grpCustomerInfo.SuspendLayout();
			this.grpItemSelection.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
			this.grpSummary.SuspendLayout();
			this.SuspendLayout();
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
			this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblTitle.Location = new System.Drawing.Point(25, 15);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(327, 41);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "Sales & Order Checkout";
			// 
			// grpCustomerInfo
			// 
			this.grpCustomerInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.grpCustomerInfo.Controls.Add(this.lblCustomerPhoneSearch);
			this.grpCustomerInfo.Controls.Add(this.txtSearchCustomerPhone);
			this.grpCustomerInfo.Controls.Add(this.btnFindCustomer);
			this.grpCustomerInfo.Controls.Add(this.lblInvoiceId);
			this.grpCustomerInfo.Controls.Add(this.txtInvoiceId);
			this.grpCustomerInfo.Controls.Add(this.lblInvoiceNo);
			this.grpCustomerInfo.Controls.Add(this.txtInvoiceNo);
			this.grpCustomerInfo.Controls.Add(this.txtCustomer_name);
			this.grpCustomerInfo.Controls.Add(this.lblCustomer);
			this.grpCustomerInfo.Controls.Add(this.lblSaleDate);
			this.grpCustomerInfo.Controls.Add(this.dtpSaleDate);
			this.grpCustomerInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.grpCustomerInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.grpCustomerInfo.Location = new System.Drawing.Point(25, 65);
			this.grpCustomerInfo.Name = "grpCustomerInfo";
			this.grpCustomerInfo.Size = new System.Drawing.Size(430, 240);
			this.grpCustomerInfo.TabIndex = 1;
			this.grpCustomerInfo.TabStop = false;
			this.grpCustomerInfo.Text = "Invoice & Customer Information";
			// 
			// lblCustomerPhoneSearch
			// 
			this.lblCustomerPhoneSearch.AutoSize = true;
			this.lblCustomerPhoneSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblCustomerPhoneSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblCustomerPhoneSearch.Location = new System.Drawing.Point(20, 32);
			this.lblCustomerPhoneSearch.Name = "lblCustomerPhoneSearch";
			this.lblCustomerPhoneSearch.Size = new System.Drawing.Size(99, 21);
			this.lblCustomerPhoneSearch.TabIndex = 0;
			this.lblCustomerPhoneSearch.Text = "Cust. Phone :";
			// 
			// txtSearchCustomerPhone
			// 
			this.txtSearchCustomerPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtSearchCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtSearchCustomerPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtSearchCustomerPhone.Location = new System.Drawing.Point(145, 29);
			this.txtSearchCustomerPhone.Name = "txtSearchCustomerPhone";
			this.txtSearchCustomerPhone.Size = new System.Drawing.Size(150, 29);
			this.txtSearchCustomerPhone.TabIndex = 0;
			this.txtSearchCustomerPhone.TextChanged += new System.EventHandler(this.txtSearchCustomerPhone_TextChanged);
			// 
			// btnFindCustomer
			// 
			this.btnFindCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnFindCustomer.FlatAppearance.BorderSize = 0;
			this.btnFindCustomer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnFindCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnFindCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnFindCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnFindCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnFindCustomer.Location = new System.Drawing.Point(301, 29);
			this.btnFindCustomer.Name = "btnFindCustomer";
			this.btnFindCustomer.Size = new System.Drawing.Size(99, 29);
			this.btnFindCustomer.TabIndex = 1;
			this.btnFindCustomer.Text = "Search";
			this.btnFindCustomer.UseVisualStyleBackColor = false;
			this.btnFindCustomer.Click += new System.EventHandler(this.btnFindCustomer_Click);
			// 
			// lblInvoiceId
			// 
			this.lblInvoiceId.AutoSize = true;
			this.lblInvoiceId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblInvoiceId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblInvoiceId.Location = new System.Drawing.Point(20, 153);
			this.lblInvoiceId.Name = "lblInvoiceId";
			this.lblInvoiceId.Size = new System.Drawing.Size(85, 21);
			this.lblInvoiceId.TabIndex = 0;
			this.lblInvoiceId.Text = "Invoice ID :";
			// 
			// txtInvoiceId
			// 
			this.txtInvoiceId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtInvoiceId.Enabled = false;
			this.txtInvoiceId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtInvoiceId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtInvoiceId.Location = new System.Drawing.Point(145, 150);
			this.txtInvoiceId.Name = "txtInvoiceId";
			this.txtInvoiceId.Size = new System.Drawing.Size(255, 29);
			this.txtInvoiceId.TabIndex = 2;
			// 
			// lblInvoiceNo
			// 
			this.lblInvoiceNo.AutoSize = true;
			this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblInvoiceNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblInvoiceNo.Location = new System.Drawing.Point(20, 110);
			this.lblInvoiceNo.Name = "lblInvoiceNo";
			this.lblInvoiceNo.Size = new System.Drawing.Size(91, 21);
			this.lblInvoiceNo.TabIndex = 0;
			this.lblInvoiceNo.Text = "Invoice No :";
			// 
			// txtInvoiceNo
			// 
			this.txtInvoiceNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtInvoiceNo.Enabled = false;
			this.txtInvoiceNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtInvoiceNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtInvoiceNo.Location = new System.Drawing.Point(145, 107);
			this.txtInvoiceNo.Name = "txtInvoiceNo";
			this.txtInvoiceNo.Size = new System.Drawing.Size(255, 29);
			this.txtInvoiceNo.TabIndex = 3;
			// 
			// txtCustomer_name
			// 
			this.txtCustomer_name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtCustomer_name.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtCustomer_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtCustomer_name.Location = new System.Drawing.Point(145, 64);
			this.txtCustomer_name.Name = "txtCustomer_name";
			this.txtCustomer_name.Size = new System.Drawing.Size(255, 29);
			this.txtCustomer_name.TabIndex = 4;
			this.txtCustomer_name.TextChanged += new System.EventHandler(this.txtCustomerPhone_TextChanged);
			// 
			// lblCustomer
			// 
			this.lblCustomer.AutoSize = true;
			this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblCustomer.Location = new System.Drawing.Point(20, 67);
			this.lblCustomer.Name = "lblCustomer";
			this.lblCustomer.Size = new System.Drawing.Size(86, 21);
			this.lblCustomer.TabIndex = 0;
			this.lblCustomer.Text = "Cus name :";
			// 
			// lblSaleDate
			// 
			this.lblSaleDate.AutoSize = true;
			this.lblSaleDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblSaleDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblSaleDate.Location = new System.Drawing.Point(20, 188);
			this.lblSaleDate.Name = "lblSaleDate";
			this.lblSaleDate.Size = new System.Drawing.Size(82, 21);
			this.lblSaleDate.TabIndex = 0;
			this.lblSaleDate.Text = "Sale Date :";
			// 
			// dtpSaleDate
			// 
			this.dtpSaleDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.dtpSaleDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.dtpSaleDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.dtpSaleDate.CalendarTitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.dtpSaleDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.dtpSaleDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpSaleDate.Location = new System.Drawing.Point(145, 185);
			this.dtpSaleDate.Name = "dtpSaleDate";
			this.dtpSaleDate.Size = new System.Drawing.Size(255, 29);
			this.dtpSaleDate.TabIndex = 5;
			// 
			// grpItemSelection
			// 
			this.grpItemSelection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.grpItemSelection.Controls.Add(this.lblProduct);
			this.grpItemSelection.Controls.Add(this.txtSearchProduct);
			this.grpItemSelection.Controls.Add(this.btnFindProduct);
			this.grpItemSelection.Controls.Add(this.lblQty);
			this.grpItemSelection.Controls.Add(this.txtQuantity);
			this.grpItemSelection.Controls.Add(this.btnAddItem);
			this.grpItemSelection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.grpItemSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.grpItemSelection.Location = new System.Drawing.Point(25, 315);
			this.grpItemSelection.Name = "grpItemSelection";
			this.grpItemSelection.Size = new System.Drawing.Size(430, 120);
			this.grpItemSelection.TabIndex = 2;
			this.grpItemSelection.TabStop = false;
			this.grpItemSelection.Text = "Search Product & Quantity";
			// 
			// lblProduct
			// 
			this.lblProduct.AutoSize = true;
			this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblProduct.Location = new System.Drawing.Point(20, 32);
			this.lblProduct.Name = "lblProduct";
			this.lblProduct.Size = new System.Drawing.Size(71, 21);
			this.lblProduct.TabIndex = 0;
			this.lblProduct.Text = "Product :";
			// 
			// txtSearchProduct
			// 
			this.txtSearchProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtSearchProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtSearchProduct.Location = new System.Drawing.Point(145, 29);
			this.txtSearchProduct.Name = "txtSearchProduct";
			this.txtSearchProduct.Size = new System.Drawing.Size(150, 29);
			this.txtSearchProduct.TabIndex = 0;
			this.txtSearchProduct.TextChanged += new System.EventHandler(this.txtSearchProduct_TextChanged);
			this.txtSearchProduct.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchProduct_KeyDown);
			// 
			// btnFindProduct
			// 
			this.btnFindProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnFindProduct.FlatAppearance.BorderSize = 0;
			this.btnFindProduct.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnFindProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnFindProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnFindProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnFindProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnFindProduct.Location = new System.Drawing.Point(301, 29);
			this.btnFindProduct.Name = "btnFindProduct";
			this.btnFindProduct.Size = new System.Drawing.Size(99, 29);
			this.btnFindProduct.TabIndex = 1;
			this.btnFindProduct.Text = "Find";
			this.btnFindProduct.UseVisualStyleBackColor = false;
			this.btnFindProduct.Click += new System.EventHandler(this.btnFindProduct_Click);
			// 
			// lblQty
			// 
			this.lblQty.AutoSize = true;
			this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblQty.Location = new System.Drawing.Point(20, 72);
			this.lblQty.Name = "lblQty";
			this.lblQty.Size = new System.Drawing.Size(77, 21);
			this.lblQty.TabIndex = 0;
			this.lblQty.Text = "Quantity :";
			// 
			// txtQuantity
			// 
			this.txtQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtQuantity.Location = new System.Drawing.Point(145, 69);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(90, 29);
			this.txtQuantity.TabIndex = 2;
			this.txtQuantity.Text = "1";
			// 
			// btnAddItem
			// 
			this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnAddItem.FlatAppearance.BorderSize = 0;
			this.btnAddItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnAddItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnAddItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnAddItem.Location = new System.Drawing.Point(241, 67);
			this.btnAddItem.Name = "btnAddItem";
			this.btnAddItem.Size = new System.Drawing.Size(159, 32);
			this.btnAddItem.TabIndex = 3;
			this.btnAddItem.Text = "+ Add to Cart";
			this.btnAddItem.UseVisualStyleBackColor = false;
			this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
			// 
			// dgvCart
			// 
			this.dgvCart.AllowUserToAddRows = false;
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(244)))));
			dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.dgvCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvCart.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
			this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			this.dgvCart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(84)))), ((int)(((byte)(62)))));
			dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(84)))), ((int)(((byte)(62)))));
			dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
			this.dgvCart.ColumnHeadersHeight = 35;
			this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductID,
            this.colProductName,
            this.colPrice,
            this.colQuantity,
            this.colSubtotal});
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvCart.DefaultCellStyle = dataGridViewCellStyle7;
			this.dgvCart.EnableHeadersVisualStyles = false;
			this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(223)))));
			this.dgvCart.Location = new System.Drawing.Point(475, 80);
			this.dgvCart.Name = "dgvCart";
			this.dgvCart.ReadOnly = true;
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(238)))));
			dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvCart.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
			this.dgvCart.RowHeadersVisible = false;
			this.dgvCart.RowHeadersWidth = 51;
			this.dgvCart.RowTemplate.Height = 30;
			this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvCart.Size = new System.Drawing.Size(619, 495);
			this.dgvCart.TabIndex = 3;
			// 
			// colProductID
			// 
			this.colProductID.HeaderText = "ID";
			this.colProductID.MinimumWidth = 6;
			this.colProductID.Name = "colProductID";
			this.colProductID.ReadOnly = true;
			this.colProductID.Visible = false;
			// 
			// colProductName
			// 
			this.colProductName.HeaderText = "Product Name";
			this.colProductName.MinimumWidth = 6;
			this.colProductName.Name = "colProductName";
			this.colProductName.ReadOnly = true;
			// 
			// colPrice
			// 
			this.colPrice.HeaderText = "Price";
			this.colPrice.MinimumWidth = 6;
			this.colPrice.Name = "colPrice";
			this.colPrice.ReadOnly = true;
			// 
			// colQuantity
			// 
			this.colQuantity.HeaderText = "Qty";
			this.colQuantity.MinimumWidth = 6;
			this.colQuantity.Name = "colQuantity";
			this.colQuantity.ReadOnly = true;
			// 
			// colSubtotal
			// 
			this.colSubtotal.HeaderText = "Subtotal";
			this.colSubtotal.MinimumWidth = 6;
			this.colSubtotal.Name = "colSubtotal";
			this.colSubtotal.ReadOnly = true;
			// 
			// grpSummary
			// 
			this.grpSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.grpSummary.Controls.Add(this.lblTax);
			this.grpSummary.Controls.Add(this.txtTax);
			this.grpSummary.Controls.Add(this.lblDiscount);
			this.grpSummary.Controls.Add(this.txtDiscount);
			this.grpSummary.Controls.Add(this.lblPaymentMethod);
			this.grpSummary.Controls.Add(this.cmbPaymentMethod);
			this.grpSummary.Controls.Add(this.lblGrandTotalTitle);
			this.grpSummary.Controls.Add(this.lblGrandTotalValue);
			this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.grpSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.grpSummary.Location = new System.Drawing.Point(25, 442);
			this.grpSummary.Name = "grpSummary";
			this.grpSummary.Size = new System.Drawing.Size(430, 195);
			this.grpSummary.TabIndex = 4;
			this.grpSummary.TabStop = false;
			this.grpSummary.Text = "Payment & Total Summary";
			// 
			// lblTax
			// 
			this.lblTax.AutoSize = true;
			this.lblTax.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblTax.Location = new System.Drawing.Point(20, 32);
			this.lblTax.Name = "lblTax";
			this.lblTax.Size = new System.Drawing.Size(38, 21);
			this.lblTax.TabIndex = 0;
			this.lblTax.Text = "Tax :";
			// 
			// txtTax
			// 
			this.txtTax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtTax.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtTax.Location = new System.Drawing.Point(151, 29);
			this.txtTax.Name = "txtTax";
			this.txtTax.ReadOnly = true;
			this.txtTax.Size = new System.Drawing.Size(249, 29);
			this.txtTax.TabIndex = 0;
			this.txtTax.Text = "0";
			this.txtTax.TextChanged += new System.EventHandler(this.txtTax_TextChanged);
			// 
			// lblDiscount
			// 
			this.lblDiscount.AutoSize = true;
			this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblDiscount.Location = new System.Drawing.Point(20, 70);
			this.lblDiscount.Name = "lblDiscount";
			this.lblDiscount.Size = new System.Drawing.Size(78, 21);
			this.lblDiscount.TabIndex = 0;
			this.lblDiscount.Text = "Discount :";
			// 
			// txtDiscount
			// 
			this.txtDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtDiscount.Location = new System.Drawing.Point(151, 67);
			this.txtDiscount.Name = "txtDiscount";
			this.txtDiscount.ReadOnly = true;
			this.txtDiscount.Size = new System.Drawing.Size(249, 29);
			this.txtDiscount.TabIndex = 1;
			this.txtDiscount.Text = "0";
			this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
			// 
			// lblPaymentMethod
			// 
			this.lblPaymentMethod.AutoSize = true;
			this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblPaymentMethod.Location = new System.Drawing.Point(20, 108);
			this.lblPaymentMethod.Name = "lblPaymentMethod";
			this.lblPaymentMethod.Size = new System.Drawing.Size(113, 21);
			this.lblPaymentMethod.TabIndex = 0;
			this.lblPaymentMethod.Text = "Payment Type :";
			// 
			// cmbPaymentMethod
			// 
			this.cmbPaymentMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.cmbPaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.cmbPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.cmbPaymentMethod.FormattingEnabled = true;
			this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Zaad",
            "Edahab ",
            "Cash",
            "Wallet bank "});
			this.cmbPaymentMethod.Location = new System.Drawing.Point(151, 105);
			this.cmbPaymentMethod.Name = "cmbPaymentMethod";
			this.cmbPaymentMethod.Size = new System.Drawing.Size(249, 29);
			this.cmbPaymentMethod.TabIndex = 2;
			this.cmbPaymentMethod.Text = "Cash";
			// 
			// lblGrandTotalTitle
			// 
			this.lblGrandTotalTitle.AutoSize = true;
			this.lblGrandTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblGrandTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblGrandTotalTitle.Location = new System.Drawing.Point(20, 150);
			this.lblGrandTotalTitle.Name = "lblGrandTotalTitle";
			this.lblGrandTotalTitle.Size = new System.Drawing.Size(126, 25);
			this.lblGrandTotalTitle.TabIndex = 0;
			this.lblGrandTotalTitle.Text = "Grand Total :";
			// 
			// lblGrandTotalValue
			// 
			this.lblGrandTotalValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
			this.lblGrandTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
			this.lblGrandTotalValue.Location = new System.Drawing.Point(145, 144);
			this.lblGrandTotalValue.Name = "lblGrandTotalValue";
			this.lblGrandTotalValue.Size = new System.Drawing.Size(255, 35);
			this.lblGrandTotalValue.TabIndex = 3;
			this.lblGrandTotalValue.Text = "$0.00";
			this.lblGrandTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// btnClearCart
			// 
			this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnClearCart.FlatAppearance.BorderSize = 0;
			this.btnClearCart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnClearCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnClearCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnClearCart.Location = new System.Drawing.Point(475, 585);
			this.btnClearCart.Name = "btnClearCart";
			this.btnClearCart.Size = new System.Drawing.Size(114, 42);
			this.btnClearCart.TabIndex = 7;
			this.btnClearCart.Text = "Clear Cart";
			this.btnClearCart.UseVisualStyleBackColor = false;
			this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
			// 
			// btnRemoveItem
			// 
			this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnRemoveItem.FlatAppearance.BorderSize = 0;
			this.btnRemoveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnRemoveItem.Location = new System.Drawing.Point(595, 585);
			this.btnRemoveItem.Name = "btnRemoveItem";
			this.btnRemoveItem.Size = new System.Drawing.Size(125, 42);
			this.btnRemoveItem.TabIndex = 6;
			this.btnRemoveItem.Text = "Remove Item";
			this.btnRemoveItem.UseVisualStyleBackColor = false;
			this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
			// 
			// btnSaveOnly
			// 
			this.btnSaveOnly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnSaveOnly.FlatAppearance.BorderSize = 0;
			this.btnSaveOnly.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnSaveOnly.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnSaveOnly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSaveOnly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnSaveOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnSaveOnly.Location = new System.Drawing.Point(726, 585);
			this.btnSaveOnly.Name = "btnSaveOnly";
			this.btnSaveOnly.Size = new System.Drawing.Size(143, 42);
			this.btnSaveOnly.TabIndex = 5;
			this.btnSaveOnly.Text = "Save && Close";
			this.btnSaveOnly.UseVisualStyleBackColor = false;
			this.btnSaveOnly.Click += new System.EventHandler(this.btnSaveOnly_Click);
			// 
			// btnSaveAndPrint
			// 
			this.btnSaveAndPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnSaveAndPrint.FlatAppearance.BorderSize = 0;
			this.btnSaveAndPrint.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnSaveAndPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnSaveAndPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSaveAndPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnSaveAndPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnSaveAndPrint.Location = new System.Drawing.Point(875, 586);
			this.btnSaveAndPrint.Name = "btnSaveAndPrint";
			this.btnSaveAndPrint.Size = new System.Drawing.Size(125, 42);
			this.btnSaveAndPrint.TabIndex = 6;
			this.btnSaveAndPrint.Text = "Save && Print";
			this.btnSaveAndPrint.UseVisualStyleBackColor = false;
			this.btnSaveAndPrint.Click += new System.EventHandler(this.btnCompleteSale_Click);
			// 
			// btnCloseForm
			// 
			this.btnCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
			this.btnCloseForm.FlatAppearance.BorderSize = 0;
			this.btnCloseForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(159)))), ((int)(((byte)(105)))));
			this.btnCloseForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(188)))), ((int)(((byte)(124)))));
			this.btnCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCloseForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnCloseForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnCloseForm.Location = new System.Drawing.Point(1010, 586);
			this.btnCloseForm.Name = "btnCloseForm";
			this.btnCloseForm.Size = new System.Drawing.Size(80, 42);
			this.btnCloseForm.TabIndex = 7;
			this.btnCloseForm.Text = "Cancel";
			this.btnCloseForm.UseVisualStyleBackColor = false;
			this.btnCloseForm.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// printDocument1
			// 
			this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
			// 
			// printPreviewDialog1
			// 
			this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.printDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.printPreviewDialog1.Load += new System.EventHandler(this.printPreviewDialog1_Load);
			// 
			// txtcustomer_id
			// 
			this.txtcustomer_id.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtcustomer_id.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtcustomer_id.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtcustomer_id.Location = new System.Drawing.Point(367, 12);
			this.txtcustomer_id.Name = "txtcustomer_id";
			this.txtcustomer_id.Size = new System.Drawing.Size(90, 29);
			this.txtcustomer_id.TabIndex = 2;
			this.txtcustomer_id.Visible = false;
			// 
			// txtProduct_name
			// 
			this.txtProduct_name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.txtProduct_name.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.txtProduct_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.txtProduct_name.Location = new System.Drawing.Point(475, 12);
			this.txtProduct_name.Name = "txtProduct_name";
			this.txtProduct_name.Size = new System.Drawing.Size(150, 29);
			this.txtProduct_name.TabIndex = 0;
			this.txtProduct_name.Visible = false;
			// 
			// lblExchangeRateTitle
			// 
			this.lblExchangeRateTitle.AutoSize = true;
			this.lblExchangeRateTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblExchangeRateTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.lblExchangeRateTitle.Location = new System.Drawing.Point(646, 9);
			this.lblExchangeRateTitle.Name = "lblExchangeRateTitle";
			this.lblExchangeRateTitle.Size = new System.Drawing.Size(199, 23);
			this.lblExchangeRateTitle.TabIndex = 0;
			this.lblExchangeRateTitle.Text = "1 Dollar / Shilling Rate:";
			this.lblExchangeRateTitle.Visible = false;
			// 
			// lblExchangeRateDisplay
			// 
			this.lblExchangeRateDisplay.AutoSize = true;
			this.lblExchangeRateDisplay.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
			this.lblExchangeRateDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
			this.lblExchangeRateDisplay.Location = new System.Drawing.Point(651, 41);
			this.lblExchangeRateDisplay.Name = "lblExchangeRateDisplay";
			this.lblExchangeRateDisplay.Size = new System.Drawing.Size(273, 23);
			this.lblExchangeRateDisplay.TabIndex = 1;
			this.lblExchangeRateDisplay.Text = "Current Rate: 1 USD = 11,500 SLSH";
			this.lblExchangeRateDisplay.Visible = false;
			// 
			// cmbCurrencyMode
			// 
			this.cmbCurrencyMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.cmbCurrencyMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbCurrencyMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.cmbCurrencyMode.FormattingEnabled = true;
			this.cmbCurrencyMode.Location = new System.Drawing.Point(851, 8);
			this.cmbCurrencyMode.Name = "cmbCurrencyMode";
			this.cmbCurrencyMode.Size = new System.Drawing.Size(158, 24);
			this.cmbCurrencyMode.TabIndex = 8;
			this.cmbCurrencyMode.Visible = false;
			// 
			// frmManageSale
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
			this.ClientSize = new System.Drawing.Size(1106, 650);
			this.Controls.Add(this.cmbCurrencyMode);
			this.Controls.Add(this.btnClearCart);
			this.Controls.Add(this.btnRemoveItem);
			this.Controls.Add(this.btnCloseForm);
			this.Controls.Add(this.btnSaveAndPrint);
			this.Controls.Add(this.btnSaveOnly);
			this.Controls.Add(this.lblExchangeRateDisplay);
			this.Controls.Add(this.lblExchangeRateTitle);
			this.Controls.Add(this.txtProduct_name);
			this.Controls.Add(this.txtcustomer_id);
			this.Controls.Add(this.grpSummary);
			this.Controls.Add(this.dgvCart);
			this.Controls.Add(this.grpItemSelection);
			this.Controls.Add(this.grpCustomerInfo);
			this.Controls.Add(this.lblTitle);
			this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(60)))), ((int)(((byte)(45)))));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "frmManageSale";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Key Luxury - Point of Sale (Manage Sale)";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageSale_FormClosing);
			this.Load += new System.EventHandler(this.frmManageSale_Load);
			this.grpCustomerInfo.ResumeLayout(false);
			this.grpCustomerInfo.PerformLayout();
			this.grpItemSelection.ResumeLayout(false);
			this.grpItemSelection.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
			this.grpSummary.ResumeLayout(false);
			this.grpSummary.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.GroupBox grpCustomerInfo;
		private System.Windows.Forms.Label lblCustomerPhoneSearch;
		public System.Windows.Forms.TextBox txtSearchCustomerPhone;
		public System.Windows.Forms.Button btnFindCustomer;
		private System.Windows.Forms.Label lblInvoiceId;
		public System.Windows.Forms.TextBox txtInvoiceId;
		private System.Windows.Forms.Label lblInvoiceNo;
		public System.Windows.Forms.TextBox txtInvoiceNo;
		private System.Windows.Forms.Label lblCustomer;
		private System.Windows.Forms.Label lblSaleDate;
		public System.Windows.Forms.DateTimePicker dtpSaleDate;
		private System.Windows.Forms.GroupBox grpItemSelection;
		private System.Windows.Forms.Label lblProduct;
		public System.Windows.Forms.TextBox txtSearchProduct;
		public System.Windows.Forms.Button btnFindProduct;
		private System.Windows.Forms.Label lblQty;
		public System.Windows.Forms.TextBox txtQuantity;
		public System.Windows.Forms.Button btnAddItem;
		public System.Windows.Forms.DataGridView dgvCart;
		private System.Windows.Forms.GroupBox grpSummary;
		private System.Windows.Forms.Label lblTax;
		public System.Windows.Forms.TextBox txtTax;
		private System.Windows.Forms.Label lblDiscount;
		public System.Windows.Forms.TextBox txtDiscount;
		private System.Windows.Forms.Label lblPaymentMethod;
		public System.Windows.Forms.ComboBox cmbPaymentMethod;
		private System.Windows.Forms.Label lblGrandTotalTitle;
		public System.Windows.Forms.Label lblGrandTotalValue;
		public System.Windows.Forms.Button btnClearCart;
		public System.Windows.Forms.Button btnSaveOnly;
		public System.Windows.Forms.Button btnSaveAndPrint;
		public System.Windows.Forms.Button btnCloseForm;
		public System.Windows.Forms.Button btnRemoveItem;
		private System.Drawing.Printing.PrintDocument printDocument1;
		private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductID;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
		private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
		private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
		public System.Windows.Forms.TextBox txtcustomer_id;
		public System.Windows.Forms.TextBox txtProduct_name;
		public System.Windows.Forms.TextBox txtCustomer_name;
		private System.Windows.Forms.Label lblExchangeRateTitle;
		private System.Windows.Forms.Label lblExchangeRateDisplay;
		private System.Windows.Forms.ComboBox cmbCurrencyMode;
	}
}