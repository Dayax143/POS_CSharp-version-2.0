using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace key_luxery1
{
	public partial class frmDashboard : Form
	{
		public string UserRole { get; set; } = "Admin";

		public frmDashboard()
		{
			InitializeComponent();
			this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
			this.UpdateStyles();
		}

		private void frmDashboard_Load(object sender, EventArgs e)
		{
			lblDate.Text = "Date: " + DateTime.Now.ToString("yyyy-MM-dd");
			Properties.Settings.Default.userRole = UserRole; // Store role in settings for child controls
			ApplyUserPermissions();
		}

		#region Role-Based Access Control

		public void ApplyUserPermissions()
		{
			bool isAdmin = string.Equals(UserRole, "Admin", StringComparison.OrdinalIgnoreCase);

			// Hide Admin-only sidebar and top buttons for non-admins
			BtnDashboard.Visible = isAdmin;
			PnlDashboard.Visible = isAdmin;
			btnExpense.Visible = isAdmin;
			pnlExpense.Visible = isAdmin;
			btnReport.Visible = isAdmin;
			pnlReport.Visible = isAdmin;
			BtnUsers.Visible = isAdmin;
			PnlUsers.Visible = isAdmin;

			btnProducts.Visible = isAdmin;
			pnlProducts.Visible = isAdmin;
			btnPayments.Visible = isAdmin;
			pnlPayment.Visible = isAdmin;
			btnCustomer.Visible = isAdmin;
			pnlCustomer.Visible = isAdmin;

			if (!isAdmin)
			{
				// Reposition Non-Admin top tabs cleanly
				//btnSales.Location = new Point(241, 43);
				//pnlSale.Location = new Point(241, 86);
				//btnInvoice.Location = new Point(373, 43);
				//pnlInvoice.Location = new Point(373, 86);

				// Default view for non-admin
				LoadUserControl(new uSales(), pnlSale);
			}
			else
			{
				// Default view for admin
				LoadUserControl(new uHome(), PnlDashboard);
			}
		}

		#endregion

		#region High-Performance Dynamic Navigation (Lazy Loading)
		private void LoadUserControl(object content, Panel activeIndicator)
		{
			try
			{
				// Reset all indicator panels visibility quickly
				foreach (Control ctrl in pnlTopNav.Controls)
				{
					if (ctrl is Panel p && p != pnlTopNav) p.Visible = false;
				}
				foreach (Control ctrl in PnlSidebar.Controls)
				{
					if (ctrl is Panel p) p.Visible = false;
				}

				if (activeIndicator != null)
					activeIndicator.Visible = true;

				// 1. If the passed object is a Form (like frmReport), show it as a dialog
				if (content is Form frm)
				{
					frm.ShowDialog();
					return;
				}

				// 2. Otherwise, if it's a UserControl, inject it into the main content area
				if (content is UserControl uc)
				{
					pnlMainContent.Controls.Clear();
					uc.Dock = DockStyle.Fill;

					// Pass role down if control supports it (e.g., uInvoice)
					if (uc is uInvoice inv) inv.UserRole = this.UserRole;

					pnlMainContent.Controls.Add(uc);
					uc.BringToFront();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error loading content: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#region Navigation Click Events

		private void BtnDashboard_Click(object sender, EventArgs e) => LoadUserControl(new uHome(), PnlDashboard);
		// Inside frmDashboard navigation click event
		private void btnSales_Click(object sender, EventArgs e)
		{
			// Instantiates uSales ONLY on click, keeping login & dashboard startup instantaneous
			LoadUserControl(new uSales(), pnlSale);
		}
		private void btnProducts_Click(object sender, EventArgs e) => LoadUserControl(new uProducts(), pnlProducts);
		private void btnInvoice_Click(object sender, EventArgs e) => LoadUserControl(new uInvoice(), pnlInvoice);
		private void btnPayments_Click(object sender, EventArgs e) => LoadUserControl(new uPayments(), pnlPayment);
		private void btnCustomer_Click(object sender, EventArgs e) => LoadUserControl(new uCustomer(), pnlCustomer);
		private void BtnUsers_Click(object sender, EventArgs e) => LoadUserControl(new uManageUsers(), PnlUsers);
		private void BtnSetting_Click(object sender, EventArgs e) => LoadUserControl(new uSettings(), PnlSetting);
		private void BtnAbout_Click(object sender, EventArgs e) => LoadUserControl(new uAbout(), PnlAbout);

		private void btnExpense_Click(object sender, EventArgs e)
		{
			frmExpense expense = new frmExpense();
			LoadUserControl(expense, pnlExpense);
		}

		private void btnReport_Click(object sender, EventArgs e)
		{
			frmReport report = new frmReport();
			// Pass the form and the indicator panel (assuming pnlReport is your indicator panel)
			LoadUserControl(report, pnlReport);
		}

		private void BtnSidebar_Click(object sender, EventArgs e)
		{
			PnlSidebar.Width = (PnlSidebar.Width >= 203) ? 0 : 203;
		}

		#endregion

		#region Logout & Password Handling

		private void btnLogout_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				frmLogin loginForm = new frmLogin();
				if (loginForm != null) loginForm.Show();
				//frmDashboard dash = new frmDashboard();
				Hide();
			}
		}

		private void btnChangePassword_Click(object sender, EventArgs e)
		{
			try
			{
				using (var changePass = new frmChangePassword())
				{
					changePass.txtUsername.Text = lblUsername.Text;
					changePass.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frmDashboard_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		#endregion
	}
	#endregion // High-Performance Dynamic Navigation (Lazy Loading)

	#region Navigation Click Events

	#endregion // Navigation Click Events

	#region Logout & Password Handling

	#endregion // Logout & Password Handling
}