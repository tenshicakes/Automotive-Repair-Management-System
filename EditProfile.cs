using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Olvarra_Capstone
{
    public partial class EditProfile : Form
    {
        private int _userID;
        private string _originalUsername;
        private string _currentPasswordHash;

        // Exposes the new username back to dashboard.cs after a successful save
        public string UpdatedUsername { get; private set; }

        public EditProfile(string currentUsername)
        {
            InitializeComponent();

            _originalUsername = currentUsername.Trim();
            UpdatedUsername = _originalUsername;

            // Populate current username and leave password fields empty
            editusername.Text = _originalUsername;
            inputoldpass.Text = "";
            newpass.Text = "";
            confirmpass.Text = "";

            LoadCurrentUserRecord();
        }
        private void EditProfile_Load(object sender, EventArgs e)
        {

        }
        private void LoadCurrentUserRecord()
        {
            try
            {
                string query = "SELECT UserID, Password FROM Users WHERE Username = @Username";
                SqlParameter[] parameters = {
                    new SqlParameter("@Username", _originalUsername)
                };

                DataTable dt = DatabaseHelper.GetTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    _userID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                    _currentPasswordHash = dt.Rows[0]["Password"].ToString();
                }
                else
                {
                    MessageBox.Show("User account could not be found in the database.", "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            string newUsername = editusername.Text.Trim();
            string oldPassword = inputoldpass.Text.Trim();
            string newPassword = newpass.Text.Trim();
            string confirmPassword = confirmpass.Text.Trim();

            // 1. Prevent blank username
            if (string.IsNullOrEmpty(newUsername))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                editusername.Focus();
                return;
            }

            // 2. Detect whether any edits were actually made
            bool isUsernameChanged = newUsername != _originalUsername;
            bool isPasswordChanged = !string.IsNullOrEmpty(newPassword) || !string.IsNullOrEmpty(confirmPassword);

            if (!isUsernameChanged && !isPasswordChanged)
            {
                // Nothing changed: close silently without requiring old password or querying DB
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            // 3. Require and verify current password for ANY change (username or password)
            if (string.IsNullOrEmpty(oldPassword))
            {
                MessageBox.Show("Please enter your current password to confirm these changes.", "Authentication Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                inputoldpass.Focus();
                return;
            }

            string hashedOldPassword = HashPassword(oldPassword);
            if (!hashedOldPassword.Equals(_currentPasswordHash, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The current password you entered is incorrect.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                inputoldpass.Text = "";
                inputoldpass.Focus();
                return;
            }

            // 4. Validate new password rules if changing password
            string hashedNewPassword = "";
            if (isPasswordChanged)
            {
                if (newPassword.Length < 8)
                {
                    MessageBox.Show("New password must be at least 8 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    newpass.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirmation password do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    confirmpass.Focus();
                    return;
                }

                hashedNewPassword = HashPassword(newPassword);
                if (hashedNewPassword.Equals(_currentPasswordHash, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Your new password cannot be the same as your current password.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    newpass.Text = "";
                    confirmpass.Text = "";
                    newpass.Focus();
                    return;
                }
            }

            try
            {
                // 5. Check for duplicate username (excluding current UserID)
                if (isUsernameChanged)
                {
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserID != @UserID";
                    SqlParameter[] checkParams = {
                        new SqlParameter("@Username", newUsername),
                        new SqlParameter("@UserID", _userID)
                    };

                    int existingCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));
                    if (existingCount > 0)
                    {
                        MessageBox.Show("That username is already taken by another account. Please choose a different one.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        editusername.Focus();
                        return;
                    }
                }

                // 6. Build and execute dynamic UPDATE query anchored by UserID
                string updateQuery;
                List<SqlParameter> updateParams = new List<SqlParameter>
                {
                    new SqlParameter("@Username", newUsername),
                    new SqlParameter("@UserID", _userID)
                };

                if (isPasswordChanged)
                {
                    updateQuery = "UPDATE Users SET Username = @Username, Password = @Password WHERE UserID = @UserID";
                    updateParams.Add(new SqlParameter("@Password", hashedNewPassword));
                }
                else
                {
                    updateQuery = "UPDATE Users SET Username = @Username WHERE UserID = @UserID";
                }

                int rowsAffected = DatabaseHelper.ExecuteQuery(updateQuery, updateParams.ToArray());

                if (rowsAffected > 0)
                {
                    UpdatedUsername = newUsername;
                    MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update profile. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while saving profile: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
