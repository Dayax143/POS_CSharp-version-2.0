using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace key_luxery1
{
	public partial class frmForgotPassword : Form
	{
		private int userId = 0;
		private string storedAnswerHash = string.Empty;
		private bool isAnswerVerified = false;

		public frmForgotPassword()
		{
			InitializeComponent();
		}

		private void frmForgotPassword_Load(object sender, EventArgs e)
		{
			txtRecoveryQuestion.ReadOnly = true;
			txtNewPassword.UseSystemPasswordChar = true;
			txtConfirmPassword.UseSystemPasswordChar = true;
			txtNewPassword.Enabled = false;
			txtConfirmPassword.Enabled = false;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Step 1: Find username & fetch recovery question
		private void btnVerifyUser_Click(object sender, EventArgs e)
		{
			string username = txtUsername.Text.Trim();

			if (username.Length == 0)
			{
				MessageBox.Show("Please enter your username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsername.Focus();
				return;
			}

			// TODO: adjust table/column names to your schema
			DataTable dt = sharedClass.GetDataParam(
				"select user_id, recoveryquestion, recoveryanswer FROM tblUser WHERE Username = @username",
				new SqlParameter("@username", username));

			if (dt.Rows.Count == 0)
			{
				userId = 0;
				storedAnswerHash = string.Empty;
				txtRecoveryQuestion.Clear();
				MessageBox.Show("Username not found. Please verify your entry.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			DataRow row = dt.Rows[0];
			userId = Convert.ToInt32(row["User_ID"]);
			txtRecoveryQuestion.Text = row["recoveryquestion"].ToString();
			storedAnswerHash = row["recoveryanswer"].ToString();
			txtAnswer.Focus();
		}

		// Step 2: Validate answer, then update password
		private void btnReset_Click(object sender, EventArgs e)
		{
			if (userId == 0 || string.IsNullOrWhiteSpace(txtRecoveryQuestion.Text))
			{
				MessageBox.Show("Please enter a valid username and click 'Find' first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// ---- Phase 1: verify the security answer ----
			if (!isAnswerVerified)
			{
				if (string.IsNullOrWhiteSpace(txtAnswer.Text))
				{
					MessageBox.Show("Please enter your security answer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtAnswer.Focus();
					return;
				}

				string entered = txtAnswer.Text.Trim();
				string stored = (storedAnswerHash ?? string.Empty).Trim();

				// Accept the answer stored as plain text or AES-encrypted (case-insensitive for plain text)
				bool answerOk =
					string.Equals(entered, stored, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(Encrypt(entered), stored, StringComparison.Ordinal) ||
					string.Equals(Encrypt(entered.ToLowerInvariant()), stored, StringComparison.Ordinal);

				if (!answerOk)
				{
					MessageBox.Show("Incorrect Security Answer. Please try again.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtAnswer.Clear();
					txtAnswer.Focus();
					return;
				}

				isAnswerVerified = true;
				txtNewPassword.Enabled = true;
				txtConfirmPassword.Enabled = true;
				txtUsername.Enabled = false;
				txtAnswer.Enabled = false;
				btnVerifyUser.Enabled = false;

				MessageBox.Show("Security Answer Verified! Please enter your new password below.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtNewPassword.Focus();
				return;
			}

			// ---- Phase 2: update the password ----
			if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
			{
				MessageBox.Show("Please enter a new password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNewPassword.Focus();
				return;
			}

			if (txtNewPassword.Text.Length < 6)
			{
				MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNewPassword.Focus();
				return;
			}

			if (txtNewPassword.Text != txtConfirmPassword.Text)
			{
				MessageBox.Show("Passwords do not match. Please re-enter.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtConfirmPassword.Clear();
				txtConfirmPassword.Focus();
				return;
			}

			int affected = sharedClass.ExecuteNonQueryParam(
				"UPDATE tblUser SET Password = @password WHERE User_ID = @id",
				new SqlParameter("@password", Encrypt(txtNewPassword.Text)),
				new SqlParameter("@id", userId));

			if (affected > 0)
			{
				MessageBox.Show("Your password has been successfully renewed!", "Password Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.Close();
			}
			else if (affected == 0)
			{
				MessageBox.Show("Could not update the password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			// affected == -1: sharedClass already showed the DB error message
		}

		private static readonly string SecretKey = "0123456789abcdef0123456789abcdef"; // Must be exactly 32 characters

		// Must be identical to the Encrypt used by your login/registration forms
		private static string Encrypt(string plainText)
		{
			if (string.IsNullOrEmpty(plainText)) return plainText;

			byte[] iv = new byte[16];
			byte[] array;

			using (Aes aes = Aes.Create())
			{
				aes.Key = Encoding.UTF8.GetBytes(SecretKey);
				aes.IV = iv;

				ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
					{
						using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
						{
							streamWriter.Write(plainText);
						}
						array = memoryStream.ToArray();
					}
				}
			}

			return Convert.ToBase64String(array);
		}
	}
}