using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace key_luxery1
{
	public partial class frmManageInvoice : Form
	{
		sharedClass db = new sharedClass();
		private string selectedInvoiceNoForPrint = "";
		string userRole = Properties.Settings.Default.userRole;

		public frmManageInvoice()
		{
			InitializeComponent();

			// make sure both documents are connected to their drawing code
			printDocument1.PrintPage -= printDocument1_PrintPage;
			printDocument1.PrintPage += printDocument1_PrintPage;
			printDocument2.PrintPage -= printDocument2_PrintPage;
			printDocument2.PrintPage += printDocument2_PrintPage;
		}

		public string UserRole { get; set; } = "";

		// Makes text safe to put inside a SQL string
		private static string Esc(string s)
		{
			return (s ?? "").Replace("'", "''");
		}

		private void frmManageInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				LoadInvoices();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error loading invoices: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		// --- 1. LOAD INVOICES ---
		public void LoadInvoices()
		{
			try
			{
				string query = @"SELECT invoice_id AS [ID], 
                                        invoice_no AS [Invoice No], 
                                        customer_name AS [Customer Name], 
                                        invoice_date AS [Invoice Date], 
                                        due_date AS [Due Date],
                                        subtotal AS [Subtotal ($)], 
                                        discount AS [Discount ($)], 
                                        tax AS [Tax ($)], 
                                        grand_total AS [Grand Total ($)], 
                                        total_profit AS [Profit ($)], 
                                        status AS [Status] 
                                 FROM tblInvoice 
                                 WHERE (deleted = 0 OR deleted IS NULL) AND (status != 'Canceled' AND status != 'Draft')
                                 ORDER BY invoice_id DESC";

				DataTable dt = sharedClass.GetData(query);
				dgvInvoices.DataSource = dt;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error loading invoices: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// --- 2. LIVE SEARCH FILTER ---
		private void txtSearchInvoiceNo_TextChanged(object sender, EventArgs e)
		{
			string keyword = Esc(txtSearchInvoiceNo.Text.Trim());
			try
			{
				string query = $@"SELECT invoice_id AS [ID], 
                                        invoice_no AS [Invoice No], 
                                        customer_name AS [Customer Name], 
                                        invoice_date AS [Invoice Date], 
                                        due_date AS [Due Date],
                                        subtotal AS [Subtotal ($)], 
                                        discount AS [Discount ($)], 
                                        tax AS [Tax ($)], 
                                        grand_total AS [Grand Total ($)], 
                                        total_profit AS [Profit ($)], 
                                        status AS [Status] 
                                 FROM tblInvoice 
                                 WHERE (deleted = 0 OR deleted IS NULL) 
                                   AND (status != 'Draft' AND status != 'Canceled')
                                   AND invoice_no LIKE '%{keyword}%'
                                 ORDER BY invoice_id DESC";

				DataTable dt = sharedClass.GetData(query);
				dgvInvoices.DataSource = dt;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error searching invoices: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			txtSearchInvoiceNo.Clear();
			LoadInvoices();
		}

		// --- 3. VIEW ITEMS FOR SELECTED INVOICE ---
		private void btnViewItems_Click(object sender, EventArgs e)
		{
			if (dgvInvoices.SelectedRows.Count > 0)
			{
				string invoiceId = dgvInvoices.SelectedRows[0].Cells["ID"].Value.ToString();
				string invoiceNo = dgvInvoices.SelectedRows[0].Cells["Invoice No"].Value.ToString();

				try
				{
					string query = $"SELECT product_name AS [Product], quantity AS [Qty], unit_price AS [Price], total_price AS [Total] FROM tblSale WHERE invoice_id = {invoiceId}";
					DataTable dtItems = sharedClass.GetData(query);

					string summary = $"Items Breakdown for Invoice: {invoiceNo}\n\n";
					foreach (DataRow r in dtItems.Rows)
					{
						summary += $"- {r["Product"]} (x{r["Qty"]}) @ ${Convert.ToDecimal(r["Price"]):N2} = ${Convert.ToDecimal(r["Total"]):N2}\n";
					}
					MessageBox.Show(summary, "Invoice Items", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error loading invoice items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				MessageBox.Show("Please select an invoice row to view items.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		// ======================================================================
		// 4. PRINTING
		//    btnPrintInvoice -> MINI RECEIPT (thermal)  -> printDocument1 / printPreviewDialog1
		//    btnReprint2     -> FULL PAGE INVOICE       -> printDocument2 / printPreviewDialog2
		// ======================================================================

		// Roll width: 80 = standard thermal roll, 58 = small roll
		private const float RECEIPT_PAPER_MM = 80f;

		// Logo pixels darker than this become black (0-255). Raise it if the logo prints too thin.
		private const int LOGO_THRESHOLD = 215;

		private class ReceiptData
		{
			public string InvoiceId, InvoiceNo, CustomerName, CustomerPhone, PaymentMethod, Status, User;
			public DateTime? InvoiceDate;
			public decimal Subtotal, Discount, Tax, GrandTotal;
			public DataTable Items;
		}

		private ReceiptData receipt;          // data of the invoice being printed (mini receipt)
		private Bitmap receiptLogoCache;      // black & white logo for the mini receipt, built once
		private Image fullLogoCache;          // colour logo for the full page invoice, built once

		// ---------- BUTTON 1: MINI RECEIPT ----------
		private void btnPrintInvoice_Click(object sender, EventArgs e)
		{
			if (dgvInvoices.SelectedRows.Count == 0)
			{
				MessageBox.Show("Please select an invoice row to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			selectedInvoiceNoForPrint = dgvInvoices.SelectedRows[0].Cells["Invoice No"].Value.ToString();

			try
			{
				receipt = LoadReceiptData(selectedInvoiceNoForPrint);
				if (receipt == null)
				{
					MessageBox.Show("Invoice not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				using (PrintDialog printDialog = new PrintDialog())
				{
					printDialog.Document = printDocument1;
					if (printDialog.ShowDialog() != DialogResult.OK) return;
				}

				// Cut the paper to the exact receipt length (units = 1/100 inch)
				float paperW = RECEIPT_PAPER_MM / 25.4f * 100f;
				float paperH = MeasureReceiptHeight(receipt, paperW);
				printDocument1.DefaultPageSettings.PaperSize = new PaperSize("Receipt", (int)Math.Round(paperW), (int)Math.Ceiling(paperH));
				printDocument1.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

				printPreviewDialog1.Document = printDocument1;
				if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
				{
					printDocument1.Print();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Printing error: " + ex.Message, "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		// ---------- BUTTON 2: FULL PAGE INVOICE ----------
		private void btnReprint2_Click(object sender, EventArgs e)
		{
			if (dgvInvoices.SelectedRows.Count == 0)
			{
				MessageBox.Show("Please select an invoice row to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			selectedInvoiceNoForPrint = dgvInvoices.SelectedRows[0].Cells["Invoice No"].Value.ToString();

			try
			{
				// check the invoice exists before opening anything
				if (LoadReceiptData(selectedInvoiceNoForPrint) == null)
				{
					MessageBox.Show("Invoice not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				using (PrintDialog printDialog = new PrintDialog())
				{
					printDialog.Document = printDocument2;
					if (printDialog.ShowDialog() != DialogResult.OK) return;
				}

				// Full invoice uses a normal sheet (A5 if available, otherwise the printer default)
				try
				{
					foreach (PaperSize ps in printDocument2.PrinterSettings.PaperSizes)
					{
						if (ps.Kind == PaperKind.A5)
						{
							printDocument2.DefaultPageSettings.PaperSize = ps;
							break;
						}
					}
				}
				catch { }
				printDocument2.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

				printPreviewDialog2.Document = printDocument2;
				if (printPreviewDialog2.ShowDialog() == DialogResult.OK)
				{
					printDocument2.Print();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Printing error: " + ex.Message, "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		// ---------- MINI RECEIPT: PRINT PAGE ----------
		private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
		{
			try
			{
				if (receipt == null)
				{
					if (string.IsNullOrEmpty(selectedInvoiceNoForPrint)) return;
					receipt = LoadReceiptData(selectedInvoiceNoForPrint);
					if (receipt == null) return;
				}

				DrawReceipt(e.Graphics, receipt, e.PageBounds.Width);
			}
			catch (Exception ex)
			{
				using (Font f = new Font("Consolas", 8f))
				{
					e.Graphics.DrawString("Receipt drawing error:\n" + ex.Message, f, Brushes.Black,
						new RectangleF(10, 10, e.PageBounds.Width - 20, e.PageBounds.Height - 20));
				}
			}
			e.HasMorePages = false;
		}

		// ---------- DATA ----------
		private ReceiptData LoadReceiptData(string invoiceNo)
		{
			string safeNo = Esc(invoiceNo);
			DataTable dtInv = sharedClass.GetData($@"SELECT invoice_id, invoice_no, subtotal, discount, tax, grand_total, invoice_date, customer_name, status
                             FROM tblInvoice WHERE invoice_no = '{safeNo}'");
			if (dtInv == null || dtInv.Rows.Count == 0) return null;

			DataRow r = dtInv.Rows[0];
			ReceiptData d = new ReceiptData();
			d.InvoiceId = r["invoice_id"].ToString();
			d.InvoiceNo = invoiceNo;
			d.CustomerName = (r["customer_name"] != DBNull.Value && r["customer_name"].ToString().Trim().Length > 0)
				? r["customer_name"].ToString() : "Walk-in Customer";
			d.InvoiceDate = r["invoice_date"] != DBNull.Value ? Convert.ToDateTime(r["invoice_date"]) : (DateTime?)null;
			d.Subtotal = r["subtotal"] != DBNull.Value ? Convert.ToDecimal(r["subtotal"]) : 0;
			d.Discount = r["discount"] != DBNull.Value ? Convert.ToDecimal(r["discount"]) : 0;
			d.Tax = r["tax"] != DBNull.Value ? Convert.ToDecimal(r["tax"]) : 0;
			d.GrandTotal = r["grand_total"] != DBNull.Value ? Convert.ToDecimal(r["grand_total"]) : 0;
			d.Status = r["status"] != DBNull.Value ? r["status"].ToString() : "Paid";
			d.User = Properties.Settings.Default.username;

			d.Items = sharedClass.GetData($"SELECT product_name, unit_price, quantity, total_price FROM tblSale WHERE invoice_id = {d.InvoiceId}");

			d.CustomerPhone = "";
			try
			{
				DataTable dtCust = sharedClass.GetData($"SELECT customer_phone FROM tblCustomer WHERE customer_name = '{Esc(d.CustomerName)}'");
				if (dtCust.Rows.Count > 0 && dtCust.Rows[0]["customer_phone"] != DBNull.Value)
					d.CustomerPhone = dtCust.Rows[0]["customer_phone"].ToString();
			}
			catch { }

			d.PaymentMethod = "";
			try
			{
				DataTable dtPay = sharedClass.GetData($"SELECT payment_method FROM tblPayment WHERE invoice_id = {d.InvoiceId}");
				foreach (DataRow pr in dtPay.Rows)
				{
					if (pr["payment_method"] == DBNull.Value) continue;
					string m = pr["payment_method"].ToString().Trim();
					if (m.Length == 0 || d.PaymentMethod.Contains(m)) continue;
					d.PaymentMethod += (d.PaymentMethod.Length > 0 ? ", " : "") + m;
				}
			}
			catch { }

			return d;
		}

		// Runs the drawing code on a dummy surface just to learn how tall the receipt is
		private float MeasureReceiptHeight(ReceiptData d, float paperW)
		{
			using (Bitmap bmp = new Bitmap(1, 1))
			using (Graphics mg = Graphics.FromImage(bmp))
			{
				mg.PageUnit = GraphicsUnit.Inch;   // 1 unit = 1/100 inch, same as the printer
				mg.PageScale = 0.01f;
				return DrawReceipt(mg, d, paperW);
			}
		}

		// ======================================================================
		// FULL PAGE INVOICE (A5) - BLACK & GOLD, DATABASE DRIVEN
		// ======================================================================

		// Returns a private copy of the logo that is safe to draw many times
		private Image GetFullLogo()
		{
			if (fullLogoCache != null) return fullLogoCache;

			try { fullLogoCache = new Bitmap(Properties.Resources.key_luxery_logo); } catch { }

			if (fullLogoCache == null)
			{
				string p = System.IO.Path.Combine(Application.StartupPath, "key_luxery_logo.png");
				if (System.IO.File.Exists(p))
				{
					try { fullLogoCache = new Bitmap(p); } catch { }
				}
			}
			return fullLogoCache;
		}

		private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
		{
			try
			{
				DrawFullInvoice(e);
			}
			catch (Exception ex)
			{
				// if anything fails, print the reason on the page so it is never blank
				using (Font f = new Font("Segoe UI", 9f))
				{
					e.Graphics.DrawString("Invoice drawing error:\n" + ex.Message, f, Brushes.Red,
						new RectangleF(40, 40, e.PageBounds.Width - 80, e.PageBounds.Height - 80));
				}
			}
			e.HasMorePages = false;
		}

		private void DrawFullInvoice(PrintPageEventArgs e)
		{
			if (string.IsNullOrEmpty(selectedInvoiceNoForPrint)) return;

			// ===== 1. FETCH DATA FIRST =====
			ReceiptData data = LoadReceiptData(selectedInvoiceNoForPrint);
			if (data == null) return;

			string customerName = data.CustomerName;
			string customerPhone = data.CustomerPhone;
			string paymentMethod = data.PaymentMethod;
			string invoiceDate = data.InvoiceDate.HasValue ? data.InvoiceDate.Value.ToString("dd-MM-yyyy") : "";
			decimal subtotal = data.Subtotal;
			decimal discount = data.Discount;
			decimal tax = data.Tax;
			decimal grandTotal = data.GrandTotal;
			string status = string.IsNullOrWhiteSpace(data.Status) ? "Paid" : data.Status.Trim();
			DataTable dtItems = data.Items;
			bool isPaid = string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase);

			// ===== 2. PAGE SETUP =====
			Graphics g = e.Graphics;
			g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

			int pageWidth = e.PageBounds.Width;
			int pageHeight = e.PageBounds.Height;

			int startX = (int)(pageWidth * 0.07f);
			int startY = (int)(pageWidth * 0.07f);
			int printableWidth = pageWidth - (startX * 2);

			float scale = (float)printableWidth / 550f;
			if (scale < 0.65f) scale = 0.65f;

			Color gold = Color.FromArgb(197, 160, 89);
			Color black = Color.FromArgb(22, 22, 22);

			using (Brush darkBlackBrush = new SolidBrush(black))
			using (Brush goldBrush = new SolidBrush(gold))
			using (Brush darkTextBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
			using (Brush lightGrayBrush = new SolidBrush(Color.FromArgb(250, 245, 232)))
			using (Brush whiteBrush = new SolidBrush(Color.White))
			using (Pen goldPen = new Pen(gold, 1))
			using (Pen thinGoldPen = new Pen(Color.FromArgb(120, gold), 0.5f))
			using (Pen darkPen = new Pen(Color.FromArgb(80, 80, 80), 1))
			using (Font invoiceLabelFont = new Font("Segoe UI", 16f * scale, FontStyle.Bold))
			using (Font logoFont = new Font("Georgia", 20f * scale, FontStyle.Bold))
			using (Font boldFont = new Font("Segoe UI", 8.5f * scale, FontStyle.Bold))
			using (Font regularFont = new Font("Segoe UI", 8.5f * scale, FontStyle.Regular))
			using (Font smallFont = new Font("Segoe UI", 7.5f * scale, FontStyle.Regular))
			using (Font stampFont = new Font("Segoe UI", 18f * scale, FontStyle.Bold))
			using (Font grandFont = new Font("Segoe UI", 20f * scale, FontStyle.Bold))
			using (StringFormat rightFormat = new StringFormat { Alignment = StringAlignment.Far })
			using (StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center })
			{
				int centerX = pageWidth / 2;

				// ===== PAGE BORDER (double gold line + corner diamonds) =====
				int m1 = (int)(startX * 0.45f);
				int m2 = m1 + (int)(5 * scale);
				g.DrawRectangle(goldPen, m1, m1, pageWidth - m1 * 2, pageHeight - m1 * 2);
				g.DrawRectangle(thinGoldPen, m2, m2, pageWidth - m2 * 2, pageHeight - m2 * 2);
				int dd = (int)(5 * scale);
				foreach (Point p in new[] {
					new Point(m1, m1), new Point(pageWidth - m1, m1),
					new Point(m1, pageHeight - m1), new Point(pageWidth - m1, pageHeight - m1) })
				{
					g.FillPolygon(goldBrush, new[] {
						new Point(p.X, p.Y - dd), new Point(p.X + dd, p.Y),
						new Point(p.X, p.Y + dd), new Point(p.X - dd, p.Y) });
				}

				int offset = 0;

				// ===== LOGO (TOP CENTER) =====
				int logoTop = startY + offset;
				Image logoImg = GetFullLogo();   // shared copy: never dispose it here

				if (logoImg != null)
				{
					g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
					g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

					// Crop the empty white margin at the top and bottom of the PNG
					int srcY = (int)(logoImg.Height * 0.04f);
					int srcH = (int)(logoImg.Height * 0.88f);

					int logoH = (int)(115 * scale);
					int logoW = (int)(logoH * ((float)logoImg.Width / srcH));
					Rectangle dest = new Rectangle(centerX - logoW / 2, logoTop, logoW, logoH);
					g.DrawImage(logoImg, dest, 0, srcY, logoImg.Width, srcH, GraphicsUnit.Pixel);
					offset += logoH + (int)(6 * scale);
				}
				else
				{
					DrawSpaced(g, "KEY LUXERY", logoFont, goldBrush, centerX - (int)(90 * scale), logoTop, 4f * scale);
					offset += (int)(34 * scale);
				}

				// ===== INVOICE BAND =====
				int bandH = (int)(32 * scale);
				g.FillRectangle(darkBlackBrush, startX, startY + offset, printableWidth, bandH);
				g.FillRectangle(goldBrush, startX, startY + offset, (int)(6 * scale), bandH);
				g.DrawString("INVOICE", invoiceLabelFont, goldBrush, startX + (int)(16 * scale), startY + offset + (int)(3 * scale));
				g.DrawString($"No. {selectedInvoiceNoForPrint}", boldFont, whiteBrush, startX + printableWidth - (int)(12 * scale), startY + offset + (int)(9 * scale), rightFormat);
				offset += bandH + (int)(10 * scale);

				// ===== CUSTOMER DETAILS & DATE =====
				int metaY = startY + offset;
				int labelW = (int)(60 * scale);
				int halfW = (int)(printableWidth * 0.5f);

				g.DrawString("INVOICE TO", boldFont, goldBrush, startX, metaY);
				int lineY = metaY + (int)(17 * scale);
				g.DrawLine(goldPen, startX, lineY, startX + halfW - (int)(15 * scale), lineY);

				int row1 = lineY + (int)(5 * scale);
				g.DrawString("Customer:", boldFont, darkTextBrush, startX, row1);
				g.DrawString(customerName, regularFont, darkTextBrush, startX + labelW, row1);

				int row2 = row1 + (int)(18 * scale);
				g.DrawString("Phone:", boldFont, darkTextBrush, startX, row2);
				g.DrawString(string.IsNullOrWhiteSpace(customerPhone) ? "-" : customerPhone, regularFont, darkTextBrush, startX + labelW, row2);

				int rightX = startX + printableWidth;
				g.DrawString("INVOICE DATE", boldFont, goldBrush, rightX, metaY, rightFormat);
				g.DrawLine(goldPen, rightX - (int)(120 * scale), lineY, rightX, lineY);
				g.DrawString(invoiceDate, regularFont, darkTextBrush, rightX, row1, rightFormat);

				offset += (int)(72 * scale);

				// ===== WATERMARK KEY (behind the table) =====
				DrawKeyIcon(g, centerX, startY + offset + 90 * scale, 170f * scale, Color.FromArgb(18, gold));

				// ===== TABLE HEADER =====
				int tableHeaderHeight = (int)(26 * scale);
				g.FillRectangle(goldBrush, startX, startY + offset, printableWidth, tableHeaderHeight);

				int colNoX = startX + (int)(10 * scale);
				int colDescX = startX + (int)(45 * scale);
				int colPriceX = startX + (int)(printableWidth * 0.50f);
				int colUnitX = startX + (int)(printableWidth * 0.70f);
				int colTotalX = startX + printableWidth - (int)(15 * scale);
				int textPad = (int)(5 * scale);

				g.DrawString("No.", boldFont, whiteBrush, colNoX, startY + offset + textPad);
				g.DrawString("Descriptions", boldFont, whiteBrush, colDescX, startY + offset + textPad);
				g.DrawString("Unit Price", boldFont, whiteBrush, colPriceX, startY + offset + textPad, rightFormat);
				g.DrawString("Unit", boldFont, whiteBrush, colUnitX, startY + offset + textPad, centerFormat);
				g.DrawString("Price", boldFont, whiteBrush, colTotalX, startY + offset + textPad, rightFormat);

				offset += tableHeaderHeight;

				// ===== TABLE ROWS (from tblSale) =====
				int rowHeight = (int)(26 * scale);
				int rowCounter = 1;

				if (dtItems != null)
				{
					foreach (DataRow row in dtItems.Rows)
					{
						string pName = row["product_name"].ToString();
						decimal priceVal = Convert.ToDecimal(row["unit_price"]);
						int qtyVal = Convert.ToInt32(row["quantity"]);
						decimal lineTotal = Convert.ToDecimal(row["total_price"]);

						int rowY = startY + offset;
						if (rowCounter % 2 == 0)
							g.FillRectangle(lightGrayBrush, startX, rowY, printableWidth, rowHeight);

						g.DrawLine(thinGoldPen, startX, rowY + rowHeight, startX + printableWidth, rowY + rowHeight);
						g.FillRectangle(goldBrush, startX, rowY, (int)(3 * scale), rowHeight);

						g.DrawString(rowCounter.ToString("D2"), regularFont, darkTextBrush, colNoX, rowY + textPad);
						g.DrawString(pName, regularFont, darkTextBrush, colDescX, rowY + textPad);
						g.DrawString(priceVal.ToString("N2"), regularFont, darkTextBrush, colPriceX, rowY + textPad, rightFormat);
						g.DrawString(qtyVal.ToString("D2"), regularFont, darkTextBrush, colUnitX, rowY + textPad, centerFormat);
						g.DrawString(lineTotal.ToString("N2"), regularFont, darkTextBrush, colTotalX, rowY + textPad, rightFormat);

						offset += rowHeight;
						rowCounter++;
					}
				}

				offset += (int)(12 * scale);   // small gap after the last row

				// ===== LOWER SECTION: PAYMENT INFO (left) + TOTALS TABLE (right) =====
				int blockY = startY + offset;
				int sidebarWidth = (int)(printableWidth * 0.38f);

				int tableW = (int)(printableWidth * 0.48f);
				int tableX = startX + printableWidth - tableW;
				int smallRowH = (int)(22 * scale);
				int grandH = (int)(44 * scale);
				int pad = (int)(10 * scale);

				int ty = blockY;
				ty = DrawTotalRow(g, "Sub Total", $"${subtotal:N2}", tableX, ty, tableW, smallRowH, regularFont, darkTextBrush, goldPen, lightGrayBrush, pad);
				ty = DrawTotalRow(g, "GST Tax (2.5%)", $"${tax:N2}", tableX, ty, tableW, smallRowH, regularFont, darkTextBrush, goldPen, null, pad);
				ty = DrawTotalRow(g, "Discount", (discount > 0 ? "-" : "") + $"${discount:N2}", tableX, ty, tableW, smallRowH, regularFont, darkTextBrush, goldPen, lightGrayBrush, pad);

				// Grand total (bigger, black bar with gold text)
				g.FillRectangle(darkBlackBrush, tableX, ty, tableW, grandH);
				g.FillRectangle(goldBrush, tableX, ty, tableW, (int)(3 * scale));
				using (StringFormat midLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
				using (StringFormat midRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
				{
					RectangleF gr = new RectangleF(tableX + pad, ty + (int)(3 * scale), tableW - pad * 2, grandH - (int)(3 * scale));
					g.DrawString("GRAND TOTAL", boldFont, whiteBrush, gr, midLeft);
					g.DrawString($"${grandTotal:N2}", grandFont, goldBrush, gr, midRight);
				}
				ty += grandH;

				// Left black sidebar, same height as the totals table
				int blockH = Math.Max(ty - blockY, (int)(95 * scale));
				g.FillRectangle(darkBlackBrush, startX, blockY, sidebarWidth, blockH);
				g.FillRectangle(goldBrush, startX, blockY, sidebarWidth, (int)(3 * scale));
				g.DrawString(isPaid ? "Thank you for your payment" : "Thank you", boldFont, goldBrush, startX + pad, blockY + (int)(9 * scale));
				string paymentInfoText = $"Payment Info:\nMethod: {(string.IsNullOrWhiteSpace(paymentMethod) ? "-" : paymentMethod)}\nStatus: {status}\nUser: {Properties.Settings.Default.username}";
				g.DrawString(paymentInfoText, smallFont, whiteBrush, startX + pad, blockY + (int)(30 * scale));

				// PAID stamp (only when paid)
				if (isPaid)
				{
					var state = g.Save();
					g.TranslateTransform(startX + sidebarWidth + (tableX - (startX + sidebarWidth)) / 2f, blockY + blockH / 2f);
					g.RotateTransform(-14);
					using (Pen stampPen = new Pen(Color.FromArgb(150, gold), 2f * scale))
					using (Brush stampBrush = new SolidBrush(Color.FromArgb(150, gold)))
					{
						SizeF sz = g.MeasureString("PAID", stampFont);
						g.DrawRectangle(stampPen, -sz.Width / 2 - 4, -sz.Height / 2 - 2, sz.Width + 8, sz.Height + 4);
						g.DrawString("PAID", stampFont, stampBrush, -sz.Width / 2, -sz.Height / 2);
					}
					g.Restore(state);
				}

				// Signature (right, under the totals table)
				int signWidth = (int)(150 * scale);
				int signX = startX + printableWidth - signWidth;
				int signY = blockY + blockH + (int)(28 * scale);
				g.DrawLine(darkPen, signX, signY, startX + printableWidth, signY);
				g.DrawString("Manager signature", smallFont, darkTextBrush, signX, signY + (int)(3 * scale));

				offset = (signY - startY) + (int)(24 * scale);

				// ===== FOOTER (ANCHORED TO PAGE BOTTOM) =====
				int footerHeight = (int)(38 * scale);
				int footerY = pageHeight - startY - footerHeight;

				// Safety: if a long invoice reaches the footer area, push the footer below the content
				int contentBottom = startY + offset;
				if (footerY < contentBottom) footerY = contentBottom;

				g.FillRectangle(darkBlackBrush, startX, footerY, printableWidth, footerHeight);
				g.FillRectangle(goldBrush, startX, footerY, printableWidth, (int)(3 * scale));

				string contactFooterText = "Tel: +01234567890   |   Email: keyluxery@gmail.com   |   Jigjigayar, Road NO.1, Hargeisa, Somaliland";

				float padX = 10f * scale;
				RectangleF footerTextRect = new RectangleF(
					startX + padX,
					footerY + (int)(3 * scale),
					printableWidth - padX * 2,
					footerHeight - (int)(3 * scale));

				// Shrink the font until the text fits on one line
				float fontSize = 7.5f * scale;
				Font footerFont = new Font("Segoe UI", fontSize, FontStyle.Regular);
				while (g.MeasureString(contactFooterText, footerFont).Width > footerTextRect.Width && fontSize > 4f)
				{
					footerFont.Dispose();
					fontSize -= 0.25f;
					footerFont = new Font("Segoe UI", fontSize, FontStyle.Regular);
				}

				using (footerFont)
				using (StringFormat footerFormat = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center,
					FormatFlags = StringFormatFlags.NoWrap
				})
				{
					g.DrawString(contactFooterText, footerFont, whiteBrush, footerTextRect, footerFormat);
				}
			}
		}

		// ---------- HELPERS ----------

		// Logo converted to pure black & white so it prints sharp on a thermal printer
		private Bitmap GetReceiptLogo()
		{
			if (receiptLogoCache != null) return receiptLogoCache;

			Image src = null;
			bool fromFile = false;
			try { src = Properties.Resources.key_luxery_logo; } catch { }
			if (src == null)
			{
				string p = System.IO.Path.Combine(Application.StartupPath, "key_luxery_logo.png");
				if (System.IO.File.Exists(p)) { src = Image.FromFile(p); fromFile = true; }
			}
			if (src == null) return null;

			try
			{
				// Crop the empty margin at the top/bottom of the PNG
				int srcY = (int)(src.Height * 0.04f);
				int srcH = (int)(src.Height * 0.88f);
				int w = 360;
				int h = Math.Max(1, (int)(w * (float)srcH / src.Width));

				Bitmap bmp = new Bitmap(w, h);
				using (Graphics gg = Graphics.FromImage(bmp))
				{
					gg.Clear(Color.White);
					gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
					gg.DrawImage(src, new Rectangle(0, 0, w, h), 0, srcY, src.Width, srcH, GraphicsUnit.Pixel);
				}

				for (int py = 0; py < h; py++)
				{
					for (int px = 0; px < w; px++)
					{
						Color c = bmp.GetPixel(px, py);
						int lum = (c.R * 30 + c.G * 59 + c.B * 11) / 100;
						bmp.SetPixel(px, py, lum < LOGO_THRESHOLD ? Color.Black : Color.White);
					}
				}

				receiptLogoCache = bmp;
				return bmp;
			}
			finally
			{
				if (fromFile) src.Dispose();
			}
		}

		// ---------- THE MINI RECEIPT ----------
		// Draws top-to-bottom and returns the final Y (= receipt height). Units: 1/100 inch.
		private float DrawReceipt(Graphics g, ReceiptData d, float paperW)
		{
			g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

			float W = Math.Min(paperW - 32f, 283f);   // printable width (72 mm on an 80 mm roll)
			float x0 = (paperW - W) / 2f;
			float x1 = x0 + W;
			float cx = paperW / 2f;
			float y = 12f;

			string status = string.IsNullOrWhiteSpace(d.Status) ? "Paid" : d.Status.Trim();
			string payMethod = string.IsNullOrWhiteSpace(d.PaymentMethod) ? "-" : d.PaymentMethod;

			using (Font brandFont = new Font("Georgia", 14f, FontStyle.Bold))
			using (Font totalFont = new Font("Consolas", 12f, FontStyle.Bold))
			using (Font mono = new Font("Consolas", 8f))
			using (Font monoB = new Font("Consolas", 8f, FontStyle.Bold))
			using (Font small = new Font("Consolas", 7f))
			using (Font stampFont = new Font("Consolas", 15f, FontStyle.Bold))
			using (Pen thin = new Pen(Color.Black, 0.8f))
			using (Pen thick = new Pen(Color.Black, 2f))
			using (Pen dashed = new Pen(Color.Black, 0.9f) { DashPattern = new float[] { 3f, 3f } })
			using (StringFormat right = new StringFormat { Alignment = StringAlignment.Far })
			using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center })
			using (StringFormat wrap = new StringFormat())
			{
				// ----- small drawing helpers -----
				float LineH(Font f) => f.GetHeight(g);
				string Spaced(string s) => string.Join(" ", s.ToCharArray());

				void Center(string s, Font f)
				{
					float h = g.MeasureString(s, f, (int)W, center).Height;
					g.DrawString(s, f, Brushes.Black, new RectangleF(x0, y, W, h + 2), center);
					y += h;
				}

				float Wrapped(string s, Font f, float x, float width)
				{
					float h = g.MeasureString(s, f, (int)width, wrap).Height;
					g.DrawString(s, f, Brushes.Black, new RectangleF(x, y, width, h + 2), wrap);
					return h;
				}

				void Left(string s, Font f) { y += Wrapped(s, f, x0, W); }

				void LR(string l, string r, Font f)
				{
					g.DrawString(l, f, Brushes.Black, x0, y);
					g.DrawString(r, f, Brushes.Black, new RectangleF(x0, y, W, LineH(f) + 2), right);
					y += LineH(f);
				}

				void Rule(Pen p) { y += 4; g.DrawLine(p, x0, y, x1, y); y += 5; }

				void DoubleRule()
				{
					y += 4;
					g.DrawLine(thick, x0, y, x1, y);
					g.DrawLine(thin, x0, y + 4, x1, y + 4);
					y += 10;
				}

				void Diamond(float px, float py, float r)
				{
					g.FillPolygon(Brushes.Black, new[] {
						new PointF(px, py - r), new PointF(px + r, py),
						new PointF(px, py + r), new PointF(px - r, py) });
				}

				// line - diamonds - line
				void Ornament()
				{
					float yy = y + 7;
					g.DrawLine(thin, x0, yy, cx - 24, yy);
					g.DrawLine(thin, cx + 24, yy, x1, yy);
					Diamond(cx, yy, 5f);
					Diamond(cx - 14, yy, 3f);
					Diamond(cx + 14, yy, 3f);
					y += 16;
				}

				// ===== 1. LOGO / BRAND =====
				Bitmap logo = GetReceiptLogo();
				if (logo != null)
				{
					float lw = Math.Min(W * 0.62f, 175f);
					float lh = lw * logo.Height / logo.Width;
					g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
					g.DrawImage(logo, cx - lw / 2f, y, lw, lh);
					y += lh + 4;
				}
				else
				{
					Center(Spaced("KEY LUXERY"), brandFont);
					y += 2;
				}

				// ===== 2. SHOP DETAILS =====
				Center("Jigjigayar, Road NO.1, Hargeisa, Somaliland", small);
				Center("Tel: +01234567890", mono);
				Center("keyluxery@gmail.com", small);
				y += 2;
				Ornament();

				// ===== 3. INVOICE NUMBER (double frame) =====
				float numSize = 14f;
				Font numFont = new Font("Consolas", numSize, FontStyle.Bold);
				while (g.MeasureString(d.InvoiceNo, numFont).Width > W - 24f && numSize > 8f)
				{
					numFont.Dispose();
					numSize -= 0.5f;
					numFont = new Font("Consolas", numSize, FontStyle.Bold);
				}
				using (numFont)
				{
					float boxH = LineH(monoB) + LineH(numFont) + 16f;
					g.DrawRectangle(thick, x0, y, W, boxH);
					g.DrawRectangle(thin, x0 + 4f, y + 4f, W - 8f, boxH - 8f);
					y += 7f;
					Center(Spaced("INVOICE"), monoB);
					Center(d.InvoiceNo, numFont);
					y += 9f;
				}
				y += 4f;

				// ===== 4. CUSTOMER / DATE =====
				string dateStr = d.InvoiceDate.HasValue ? d.InvoiceDate.Value.ToString("dd-MM-yyyy") : "";
				string timeStr = (d.InvoiceDate.HasValue && d.InvoiceDate.Value.TimeOfDay.Ticks > 0)
					? d.InvoiceDate.Value.ToString("hh:mm tt") : "";
				LR("Date: " + dateStr, timeStr, mono);
				Left("Customer: " + d.CustomerName, mono);
				if (!string.IsNullOrWhiteSpace(d.CustomerPhone)) Left("Phone: " + d.CustomerPhone, mono);
				Left("Cashier: " + d.User, mono);

				// ===== 5. ITEMS TABLE =====
				DoubleRule();
				float itemX = x0 + 34f;
				float priceW = 70f;
				float itemW = W - 34f - priceW;
				g.DrawString("Qty", monoB, Brushes.Black, x0, y);
				g.DrawString("Item", monoB, Brushes.Black, itemX, y);
				g.DrawString("Price", monoB, Brushes.Black, new RectangleF(x1 - priceW, y, priceW, LineH(monoB) + 2), right);
				y += LineH(monoB);
				Rule(thin);

				if (d.Items != null)
				{
					foreach (DataRow row in d.Items.Rows)
					{
						string name = row["product_name"].ToString();
						int qty = Convert.ToInt32(row["quantity"]);
						decimal unit = Convert.ToDecimal(row["unit_price"]);
						decimal total = Convert.ToDecimal(row["total_price"]);

						g.DrawString(qty.ToString(), mono, Brushes.Black, x0, y);
						g.DrawString($"${total:N2}", mono, Brushes.Black, new RectangleF(x1 - priceW, y, priceW, LineH(mono) + 2), right);
						y += Wrapped(name, mono, itemX, itemW);

						g.DrawString($"{qty} x ${unit:N2}", small, Brushes.Black, itemX, y);
						y += LineH(small) + 5f;
					}
				}

				// ===== 6. PAYMENT + TOTALS =====
				Rule(dashed);
				LR(payMethod.ToUpper(), status.ToUpper(), monoB);
				y += 6f;
				LR("Subtotal", $"${d.Subtotal:N2}", mono);
				LR("GST Tax (2.5%)", $"${d.Tax:N2}", mono);
				LR("Discount", (d.Discount > 0 ? "-" : "") + $"${d.Discount:N2}", mono);
				y += 5f;

				// Inverted total bar
				float barH = LineH(totalFont) + 10f;
				g.FillRectangle(Brushes.Black, x0, y, W, barH);
				g.DrawString("TOTAL", totalFont, Brushes.White, x0 + 8f, y + 5f);
				g.DrawString($"${d.GrandTotal:N2}", totalFont, Brushes.White, new RectangleF(x0, y + 5f, W - 8f, LineH(totalFont) + 4f), right);
				y += barH + 8f;

				// ===== 7. TRANSACTION DETAILS =====
				LR("Transaction Type:", "Sale", mono);
				LR("Payment Method:", payMethod, mono);
				LR("Status:", status, mono);
				LR("Printed:", DateTime.Now.ToString("dd-MM-yyyy HH:mm"), mono);

				// ===== 8. STAMP (only when paid) =====
				y += 8f;
				if (string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase))
				{
					float stampH = 44f;
					var st = g.Save();
					g.TranslateTransform(cx, y + stampH / 2f);
					g.RotateTransform(-10);
					SizeF ss = g.MeasureString("PAID", stampFont);
					g.DrawRectangle(thick, -ss.Width / 2f - 6f, -ss.Height / 2f - 2f, ss.Width + 12f, ss.Height + 4f);
					g.DrawString("PAID", stampFont, Brushes.Black, -ss.Width / 2f, -ss.Height / 2f);
					g.Restore(st);
					y += stampH + 6f;
				}

				// ===== 9. SIGNATURE =====
				y += 12f;
				float sigLineY = y + LineH(monoB) - 2f;
				g.DrawString("X", monoB, Brushes.Black, x0, y);
				g.DrawLine(thin, x0 + 14f, sigLineY, x0 + W * 0.72f, sigLineY);
				y += LineH(monoB) + 2f;
				g.DrawString("Customer signature", small, Brushes.Black, x0 + 14f, y);
				y += LineH(small) + 8f;

				// ===== 10. FOOTER =====
				Ornament();
				DrawKeyIcon(g, cx, y + 22f, 38f, Color.Black);
				y += 46f;
				Center(Spaced("THANK YOU"), monoB);
				Center("for shopping with Key Luxery", mono);
				y += 3f;
				Center("Customer Copy", small);
				Center("Please come again", small);
				y += 4f;
				Rule(dashed);

				return y + 24f;   // extra blank paper so the cutter doesn't slice the last line
			}
		}

		// Draws a key rotated 45 degrees centered at (cx, cy)
		private void DrawKeyIcon(Graphics g, float cx, float cy, float size, Color color)
		{
			float r = size / 2f;
			var state = g.Save();
			g.TranslateTransform(cx, cy);
			g.RotateTransform(-45);
			using (Pen ringPen = new Pen(color, r * 0.13f))
			using (Pen shaftPen = new Pen(color, r * 0.10f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
			using (Brush b = new SolidBrush(color))
			{
				g.DrawEllipse(ringPen, -r * 0.85f, -r * 0.28f, r * 0.56f, r * 0.56f); // bow
				g.DrawLine(shaftPen, -r * 0.29f, 0, r * 0.85f, 0);                      // shaft
				g.FillRectangle(b, r * 0.50f, 0, r * 0.12f, r * 0.30f);                 // tooth 1
				g.FillRectangle(b, r * 0.70f, 0, r * 0.12f, r * 0.22f);                 // tooth 2
			}
			g.Restore(state);
		}

		// Letter-spaced text (used when the logo image is missing)
		private void DrawSpaced(Graphics g, string text, Font font, Brush brush, float x, float y, float spacing)
		{
			if (string.IsNullOrEmpty(text)) return;

			float currentX = x;
			foreach (char c in text)
			{
				string character = c.ToString();
				SizeF size = g.MeasureString(character, font);
				g.DrawString(character, font, brush, currentX, y);
				currentX += size.Width + spacing;
			}
		}

		// One row of the totals table on the full-page invoice
		private int DrawTotalRow(Graphics g, string label, string value, int x, int y, int width, int height, Font font, Brush textBrush, Pen borderPen, Brush backgroundBrush, int padding)
		{
			if (backgroundBrush != null)
			{
				g.FillRectangle(backgroundBrush, x, y, width, height);
			}

			g.DrawRectangle(borderPen, x, y, width, height);

			using (StringFormat format = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
			{
				RectangleF labelRect = new RectangleF(x + padding, y, width / 2 - padding, height);
				g.DrawString(label, font, textBrush, labelRect, format);
			}

			using (StringFormat format = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
			{
				RectangleF valueRect = new RectangleF(x + width / 2, y, width / 2 - padding, height);
				g.DrawString(value, font, textBrush, valueRect, format);
			}

			return y + height;
		}

		// --- 6. SOFT DELETE INVOICE (deleted = 1) ---
		private void btnDeleteInvoice_Click(object sender, EventArgs e)
		{
			if (dgvInvoices.SelectedRows.Count > 0)
			{
				string invoiceId = dgvInvoices.SelectedRows[0].Cells["ID"].Value.ToString();
				string invoiceNo = dgvInvoices.SelectedRows[0].Cells["Invoice No"].Value.ToString();

				DialogResult result = MessageBox.Show($"Are you sure you want to delete invoice {invoiceNo}?",
					"Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (result == DialogResult.Yes)
				{
					try
					{
						string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

						// 1. Restore stock quantities for all items linked to this invoice
						string restoreStock = @"UPDATE p 
                            SET p.quantity = p.quantity + s.quantity 
                            FROM tblProduct p 
                            INNER JOIN tblSale s ON p.product_id = s.product_id 
                            WHERE s.invoice_id = " + invoiceId;
						db.ExecuteQueries(restoreStock);

						// 2. Mark payment records as deleted
						db.ExecuteQueries($"UPDATE tblPayment SET deleted = 1, last_updated = '{now}' WHERE invoice_id = {invoiceId}");

						// 3. Mark sale items as deleted
						db.ExecuteQueries($"UPDATE tblSale SET deleted = 1, last_updated = '{now}' WHERE invoice_id = {invoiceId}");

						// 4. Mark the invoice as deleted
						db.ExecuteQueries($"UPDATE tblInvoice SET deleted = 1, last_updated = '{now}' WHERE invoice_id = {invoiceId}");

						// 5. Mark the GST expense as deleted
						db.ExecuteQueries($"UPDATE tblExpenses SET deleted = 1, last_updated = '{now}' WHERE invoice_id = {invoiceId}");

						MessageBox.Show("Transaction successfully undone and marked as deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						LoadInvoices();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Error undoing transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Please select an invoice row to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void printPreviewDialog1_Load(object sender, EventArgs e)
		{
		}
	}
}