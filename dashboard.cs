
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

using WinPanel = System.Windows.Forms.Panel;

namespace Olvarra_Capstone
{
    public partial class dashboard : Form
    {
        public string currentUserRole = "";
        public string currentUsername = "";
        public dashboard(string role, string username)
        {
            InitializeComponent();
            currentUserRole = role;
            currentUsername = username;
            clocktimer.Start();
            phonenum_txtbox.KeyPress += PhoneNum_KeyPress;
            phonenum_txtbox.TextChanged += PhoneNum_TextChanged;

            fname_txtbox.KeyPress += FullName_KeyPress;
            fname_txtbox.TextChanged += FullName_TextChanged;
        }

        private void dashboard_Load(object sender, EventArgs e) 
        {
            rolelabel.Text = currentUserRole + ":";
            adminlabel.Text = currentUsername;

            clocktimer.Start();
            
            ActiveButton(homebtn);
            ShowPanel(homecontainer);

            LoadPendingJobOrdersToGrid();
            SetupPendingJobOrdersGridStyle();

            LoadProductsToInventoryGrid();
            SetupInventoryGridStyle();

            RefreshAllGrids();

            RBAC();
        }

        private void dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); 
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
               Application.Exit();
            }
        }

        private FoxButton activeButton = null;
        private void ActiveButton(FoxButton clickedBtn)
        {
            
            FoxButton[] navbarbuttons = { homebtn, registerbtn, cxbtn, srlogsbtn, accbtn };

            
            foreach (FoxButton button in navbarbuttons)
            {
                button.BaseColor = Color.FromArgb(169, 8, 28);
                button.ForeColor = Color.White;
            }

            
            clickedBtn.BaseColor = Color.White;
            clickedBtn.ForeColor = Color.FromArgb(169, 8, 28);

            activeButton = clickedBtn;

        }

        private void ShowPanel(WinPanel paneltoshow)
        {
            WinPanel[] panels = { accscontainer, homecontainer, rgstrcontainer, cstmrscontainer, srvclgscontainer };

            foreach (WinPanel panel in panels)
            {
                panel.Visible = false;
            }

            paneltoshow.Visible = true;
        }


        private void clocktimer_Tick(object sender, EventArgs e)
        {
            settime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            setdate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }




        private void RefreshAllGrids()
        {
            LoadPendingJobOrdersToGrid();
            SetupPendingJobOrdersGridStyle();

            LoadProductsToInventoryGrid();
            SetupInventoryGridStyle();

            LoadCustomerAccsToGrid();
            SetupCustomerAccsGridStyle();


            cxdetailsgrid.Refresh();
            customeraccsgrid.Refresh();
            srvclgscontainer.Refresh();
            SetupCustomerAndVehicleDetailGridStyle();

            LoadUsersToGrid();
            SetupUserGridStyle();

            CountFinishedJob();
            CountUnpaidJob();


        }


        private void RBAC()
        {

            if (currentUserRole == "Secretary")
            {
                editinventorybtn.Visible = false;
                updatejobbtn.Visible = false;
                accbtn.Visible = false;
            }

            else if (currentUserRole == "Mechanic")
            {
                editinventorybtn.Visible = false;
                registerbtn.Visible = false;
                srlogsbtn.Visible = false;
                cxbtn.Visible = false;
                accbtn.Visible = false;
                viewunpaidjob.Enabled = false;
                viewfinishjob.Enabled = false;
            }

            else if (currentUserRole == "Owner")
            {
                accbtn.Visible = false;

            }
        }



        private void openeditprofile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentUsername))
            {
                MessageBox.Show("Unable to identify the currently logged-in user.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (EditProfile profileForm = new EditProfile(currentUsername))
            {
                if (profileForm.ShowDialog() == DialogResult.OK)
                {

                    currentUsername = profileForm.UpdatedUsername;
                    adminlabel.Text = currentUsername;
                    adminlabel.Refresh();
                }
            }

            adminlabel.Refresh();
        }









        //====================== HOME BUTTON ================ HOME BUTTON ==================== HOME BUTTON ==================
        private void foxButton1_Click(object sender, EventArgs e)
        {
            ActiveButton(homebtn);
            ShowPanel(homecontainer);
            LoadPendingJobOrdersToGrid();
            SetupPendingJobOrdersGridStyle();
            LoadProductsToInventoryGrid();
            SetupInventoryGridStyle();
            RefreshAllGrids();
        }



        
        private void LoadPendingJobOrdersToGrid()
        {
            string query = "SELECT s.LogID, v.VehicleModel, v.PlateNumber, s.Issue, s.LoggedBy, s.DateLogged FROM VehicleInfo v INNER JOIN ServiceLogs s ON v.VehicleID = s.VehicleID WHERE s.Status = 'Pending'";
            DataTable dt = DatabaseHelper.GetTable(query);
            pendingjobgrid.DataSource = dt;
            pendingjobgrid.Columns["VehicleModel"].HeaderText = "Vehicle Model";
            pendingjobgrid.Columns["PlateNumber"].HeaderText = "Plate Number";
            pendingjobgrid.Columns["Issue"].HeaderText = "Issue";
            pendingjobgrid.Columns["LoggedBy"].HeaderText = "Logged By";
            pendingjobgrid.Columns["DateLogged"].HeaderText = "Date Logged";
            
        }

        private void SetupPendingJobOrdersGridStyle()
        {
            pendingjobgrid.BackgroundColor = Color.White;
            pendingjobgrid.BorderStyle = BorderStyle.None;
            pendingjobgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            pendingjobgrid.RowHeadersVisible = false;
            pendingjobgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pendingjobgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            
            pendingjobgrid.ReadOnly = true;
            pendingjobgrid.AllowUserToAddRows = false;
            
            pendingjobgrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            pendingjobgrid.DefaultCellStyle.BackColor = Color.White;
            pendingjobgrid.DefaultCellStyle.ForeColor = Color.Black;
            pendingjobgrid.DefaultCellStyle.SelectionBackColor = Color.Black;
            pendingjobgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            
            pendingjobgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            pendingjobgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            pendingjobgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            pendingjobgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            pendingjobgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            pendingjobgrid.EnableHeadersVisualStyles = false;
            pendingjobgrid.RowTemplate.Height = 40;
        }

        private void updatejobbtn_Click(object sender, EventArgs e)
        {
            if (pendingjobgrid.SelectedRows.Count == 0 && pendingjobgrid.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a pending job order first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = pendingjobgrid.SelectedCells[0].RowIndex;
            DataGridViewRow selectedRow = pendingjobgrid.Rows[rowIndex];
            string serviceLogID = selectedRow.Cells["LogID"].Value.ToString();
            string vehicleModel = selectedRow.Cells["VehicleModel"].Value.ToString();
            string plateNumber = selectedRow.Cells["PlateNumber"].Value.ToString();

            UpdatePending updateForm = new UpdatePending(serviceLogID, vehicleModel, plateNumber);
            updateForm.ShowDialog();
            RefreshAllGrids();
        }
        private void viewunpaidjob_Click(object sender, EventArgs e)
        {
            UnpaidJob unpaidJob = new UnpaidJob();
            unpaidJob.ShowDialog();
            RefreshAllGrids();
        }

        private void viewfinishjob_Click(object sender, EventArgs e)
        {
            FinishedJob finishedjob = new FinishedJob();
            finishedjob.ShowDialog();
            RefreshAllGrids();
        }





        private void LoadProductsToInventoryGrid()
        {
            string query = "SELECT PartName, StockQuantity, Price FROM SpareParts";
            DataTable dt = DatabaseHelper.GetTable(query);
            inventorygrid.DataSource = dt;

            inventorygrid.Columns["PartName"].HeaderText = "Part Name";
            inventorygrid.Columns["StockQuantity"].HeaderText = "Stocks";
            inventorygrid.Columns["Price"].HeaderText = "Price";
        }

        private void SetupInventoryGridStyle()
        {
            inventorygrid.BackgroundColor = Color.White;
            inventorygrid.BorderStyle = BorderStyle.None;
            inventorygrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            inventorygrid.RowHeadersVisible = false;
            inventorygrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            inventorygrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            inventorygrid.MultiSelect = true;
            inventorygrid.ReadOnly = true;
            inventorygrid.AllowUserToAddRows = false;
            inventorygrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            inventorygrid.DefaultCellStyle.BackColor = Color.White;
            inventorygrid.DefaultCellStyle.ForeColor = Color.Black;
            inventorygrid.DefaultCellStyle.SelectionBackColor = Color.White;
            inventorygrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            inventorygrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            inventorygrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            inventorygrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            inventorygrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            inventorygrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            inventorygrid.EnableHeadersVisualStyles = false;
            inventorygrid.RowTemplate.Height = 40;
        }

        private void homesearchbtn_Click(object sender, EventArgs e)
        {

            if (homesearchbtn.Text == "Clear")
            {
               
                LoadPendingJobOrdersToGrid();

   
                searchjob_txtbox.Text = "";

     
                homesearchbtn.Text = "Search"; 
                homesearchbtn.BaseColor = Color.Black;
                homesearchbtn.ForeColor = Color.White;

               
                return;
            }

 
            string plateToSearch = searchjob_txtbox.Text.Trim();

      
            if (string.IsNullOrEmpty(plateToSearch))
            {
                MessageBox.Show("Please enter a plate number to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            string filteredQuery = @"
                SELECT s.LogID, v.VehicleModel, v.PlateNumber, s.Issue, s.LoggedBy, s.DateLogged 
                FROM VehicleInfo v 
                INNER JOIN ServiceLogs s ON v.VehicleID = s.VehicleID 
                WHERE s.Status = 'Pending' AND v.PlateNumber = @PlateNumber";

            SqlParameter[] parameters = {
                new SqlParameter("@PlateNumber", plateToSearch)
            };

            DataTable dt = DatabaseHelper.GetTable(filteredQuery, parameters);

          
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No pending jobs found for that plate number.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; 
            }

            
            pendingjobgrid.DataSource = dt;

  
            pendingjobgrid.Columns["VehicleModel"].HeaderText = "Vehicle Model";
            pendingjobgrid.Columns["PlateNumber"].HeaderText = "Plate Number";
            pendingjobgrid.Columns["Issue"].HeaderText = "Issue";
            pendingjobgrid.Columns["LoggedBy"].HeaderText = "Logged By";
            pendingjobgrid.Columns["DateLogged"].HeaderText = "Date Logged";
            homesearchbtn.Text = "Clear";
            homesearchbtn.BaseColor = Color.Silver;
            homesearchbtn.ForeColor = Color.Black; 
        }


        private void editinventorybtn_Click(object sender, EventArgs e)
        {
            EditInventory editinv = new EditInventory();
            editinv.ShowDialog();
            LoadProductsToInventoryGrid();
        }

        private void CountFinishedJob()
        {
            try
            {
               
                string query = "SELECT COUNT(*) FROM ServiceLogs WHERE Status = 'Finished'";
                object result = DatabaseHelper.ExecuteScalar(query, null);

                int totalFinished = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                finishedjobcounter.Text = totalFinished.ToString();
            }
            catch (Exception ex)
            {
                finishedjobcounter.Text = "0";
                MessageBox.Show("Error counting finished jobs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CountUnpaidJob()
        {
            try
            {
               
                string query = @"
            SELECT COUNT(*) 
            FROM ServiceLogs s 
            LEFT JOIN PaymentLogs p ON s.LogID = p.LogID 
            WHERE p.LogID IS NULL";
                object result = DatabaseHelper.ExecuteScalar(query, null);

                int totalUnpaid = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                unpaidjobcounter.Text = totalUnpaid.ToString();
            }
            catch (Exception ex)
            {
                unpaidjobcounter.Text = "0";
                MessageBox.Show("Error counting unpaid jobs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //====================== REGISTER BUTTON ================ REGISTER BUTTON ==================== REGISTER BUTTON ==================
        private void registerbtn_Click(object sender, EventArgs e)
        {
            ActiveButton(registerbtn);
            ShowPanel(rgstrcontainer);
        }

        // ==========================================
        // PHONE NUMBER: DIGITS ONLY, MAX 11 CHARS
        // ==========================================
        private void PhoneNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

           
            int selectionLength = 0;
            foreach (Control child in phonenum_txtbox.Controls)
            {
                if (child is TextBox innerTb)
                {
                    selectionLength = innerTb.SelectionLength;
                    break;
                }
            }

            if (e.KeyChar < '0' || e.KeyChar > '9' || (phonenum_txtbox.Text.Length - selectionLength) >= 11)
            {
                e.Handled = true;
            }
        }

        private void PhoneNum_TextChanged(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in phonenum_txtbox.Text)
            {
                if (c >= '0' && c <= '9' && sb.Length < 11)
                {
                    sb.Append(c);
                }
            }

            string clean = sb.ToString();
            if (phonenum_txtbox.Text != clean)
            {
                phonenum_txtbox.Text = clean;
                SetCursorToEnd(phonenum_txtbox);
            }
        }

        // ==========================================
        // FULL NAME: LETTERS (INCLUDING Ñ/ñ) & NAME PUNCTUATION ONLY
        // ==========================================
        private void FullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            string allowedSymbols = " .'-";
            if (!char.IsLetter(e.KeyChar) && !allowedSymbols.Contains(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }
        }

        private void FullName_TextChanged(object sender, EventArgs e)
        {
            string allowedSymbols = " .'-";
            StringBuilder sb = new StringBuilder();

            foreach (char c in fname_txtbox.Text)
            {
                if (char.IsLetter(c) || allowedSymbols.Contains(c.ToString()))
                {
                    sb.Append(c);
                }
            }

            string clean = sb.ToString();
            if (fname_txtbox.Text != clean)
            {
                fname_txtbox.Text = clean;
                SetCursorToEnd(fname_txtbox);
            }
        }

        
        private void SetCursorToEnd(Control dungeonBox)
        {
            foreach (Control child in dungeonBox.Controls)
            {
                if (child is TextBox innerTextBox)
                {
                    innerTextBox.SelectionStart = innerTextBox.Text.Length;
                    break;
                }
            }
        }

        private void registervhctn_Click(object sender, EventArgs e)
        {
            string fullName = fname_txtbox.Text.Trim();
            string phone = phonenum_txtbox.Text.Trim();
            string address = address_txtbox.Text.Trim();
            string vehicleModel = vhclmodel_txtbox.Text.Trim();
            string plateNumber = platenum_txtbox.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(vehicleModel) || string.IsNullOrEmpty(plateNumber))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (!phone.All(char.IsDigit) || phone.Length > 11)
            {
                MessageBox.Show("Phone number must contain digits only and be at most 11 digits long.", "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                phonenum_txtbox.Focus();
                return;
            }

            string combinedQuery = @"
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @NewCustomerID INT;

        INSERT INTO CustomerInfo (FullName, PhoneNumber, Address) 
        VALUES (@FullName, @PhoneNumber, @Address);

        SET @NewCustomerID = SCOPE_IDENTITY();

        INSERT INTO VehicleInfo (CustomerID, VehicleModel, PlateNumber) 
        VALUES (@NewCustomerID, @VehicleModel, @PlateNumber);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH";

            SqlParameter[] parameters = {
        new SqlParameter("@FullName", fullName),
        new SqlParameter("@PhoneNumber", phone),
        new SqlParameter("@Address", address),
        new SqlParameter("@VehicleModel", vehicleModel),
        new SqlParameter("@PlateNumber", plateNumber)
    };

            try
            {
                int rowsAffected = DatabaseHelper.ExecuteQuery(combinedQuery, parameters);

                MessageBox.Show("Customer and vehicle registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAllForms();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Violation of UNIQUE KEY constraint") || ex.Message.Contains("PlateNumber"))
                {
                    MessageBox.Show("This plate number is already registered in the system.", "Duplicate Plate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void ClearAllForms()
        {
         
            fname_txtbox.Text = "";
            phonenum_txtbox.Text = "";
            address_txtbox.Text = "";
            vhclmodel_txtbox.Text = "";
            platenum_txtbox.Text = "";
        }












        //====================== CUSTOMER BUTTON ================ CUSTOMER BUTTON ==================== CUSTOMER BUTTON ==================
        private void cxbtn_Click(object sender, EventArgs e)
        {
            ActiveButton(cxbtn);
            ShowPanel(cstmrscontainer);
            LoadCustomerAccsToGrid();
            SetupCustomerAccsGridStyle();
        }


        private void LoadCustomerAccsToGrid()
            {
            string query = "SELECT CustomerID, FullName, PhoneNumber, Address FROM CustomerInfo";
            DataTable dt = DatabaseHelper.GetTable(query);
            customeraccsgrid.DataSource = dt;
            customeraccsgrid.Columns["CustomerID"].HeaderText = "Customer ID";
            customeraccsgrid.Columns["FullName"].HeaderText = "Full Name";
            customeraccsgrid.Columns["PhoneNumber"].HeaderText = "Phone Number";
            customeraccsgrid.Columns["Address"].HeaderText = "Address";
        }

        private void SetupCustomerAccsGridStyle()
        {
            customeraccsgrid.BackgroundColor = Color.White;
            customeraccsgrid.BorderStyle = BorderStyle.None;
            customeraccsgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            customeraccsgrid.RowHeadersVisible = false;
            customeraccsgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customeraccsgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customeraccsgrid.MultiSelect = true;
            customeraccsgrid.ReadOnly = true;
            customeraccsgrid.AllowUserToAddRows = false;
            customeraccsgrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            customeraccsgrid.DefaultCellStyle.BackColor = Color.White;
            customeraccsgrid.DefaultCellStyle.ForeColor = Color.Black;
            customeraccsgrid.DefaultCellStyle.SelectionBackColor = Color.Black;
            customeraccsgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            customeraccsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            customeraccsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            customeraccsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            customeraccsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            customeraccsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            customeraccsgrid.EnableHeadersVisualStyles = false;
            customeraccsgrid.RowTemplate.Height = 40;
        }


        private void cxsearchbtn_Click(object sender, EventArgs e)
        {

            if (cxsearchbtn.Text == "Clear")
            {

                LoadCustomerAccsToGrid();

                cxsearch_txtbox.Text = "";

                cxsearchbtn.Text = "Search";
                cxsearchbtn.BaseColor = Color.Black;
                cxsearchbtn.ForeColor = Color.White;


                return;
            }


            string cxToSearch = cxsearch_txtbox.Text.Trim();


            if (string.IsNullOrEmpty(cxToSearch))
            {
                MessageBox.Show("Please enter a customer name to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            string filteredQuery = @"
                SELECT CustomerID, Fullname , PhoneNumber, Address 
                FROM CustomerInfo 
                WHERE Fullname LIKE @CustomerName";

            SqlParameter[] parameters = {
                new SqlParameter("@CustomerName", "%" + cxToSearch + "%")
            };

            DataTable dt = DatabaseHelper.GetTable(filteredQuery, parameters);


            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No customers found for that name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            customeraccsgrid.DataSource = dt;

            customeraccsgrid.Columns["CustomerID"].HeaderText = "Customer ID";
            customeraccsgrid.Columns["Fullname"].HeaderText = "Full Name";
            customeraccsgrid.Columns["PhoneNumber"].HeaderText = "Phone Number";
            customeraccsgrid.Columns["Address"].HeaderText = "Address";
            cxsearchbtn.Text = "Clear";
            cxsearchbtn.BaseColor = Color.Silver;
            cxsearchbtn.ForeColor = Color.Black;
        }





        //====================== SRVC LOGS BUTTON ================ SRVC LOGS BUTTON ==================== SRVC LOGS BUTTON ==================
        private void srlogsbtn_Click(object sender, EventArgs e) 
        {
            ActiveButton(srlogsbtn);
            ShowPanel(srvclgscontainer);
           
        }


        //======================
        //EDIT CUSTOMER INFO BUTTON
        //======================
        private void foxButton2_Click(object sender, EventArgs e)
        {
      
            if (cxdetailsgrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to edit from the list.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = cxdetailsgrid.SelectedRows[0];

    
            int customerID = Convert.ToInt32(selectedRow.Cells["CustomerID"].Value);
            string currentName = selectedRow.Cells["FullName"].Value?.ToString() ?? "";
            string currentPhone = selectedRow.Cells["PhoneNumber"].Value?.ToString() ?? "";
            string currentAddress = selectedRow.Cells["Address"].Value?.ToString() ?? "";

            using (cxEditInfo editForm = new cxEditInfo(customerID, currentName, currentPhone, currentAddress))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshAllGrids();
                    searchbtn_Click(sender, e);
                }
            }
        }
        


        //======================
        //EDIT VEHICLE INFO BUTTON
        //======================
        private void vhcleditinfo_Click(object sender, EventArgs e)
        {
            if (vhclsownedgrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rowIndex = vhclsownedgrid.SelectedRows[0].Index;
            DataGridViewRow selectedRow = vhclsownedgrid.Rows[rowIndex];
            string currentModel = selectedRow.Cells["VehicleModel"].Value.ToString() ?? "";
            string currentPlate = selectedRow.Cells["PlateNumber"].Value.ToString() ?? "";



            using (vhclEditInfo editForm = new vhclEditInfo(currentModel, currentPlate))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    search_txtbox.Text = editForm.UpdatedPlateNumber;
                    searchbtn_Click(sender, e);
                }


            }
        }

        //=======================
        //NEW JOB ORDER BUTTON
        //=======================
        private void foxButton2_Click_1(object sender, EventArgs e)
        {
            
            if (vhclsownedgrid.SelectedRows.Count == 0 && vhclsownedgrid.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a vehicle row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            int rowIndex = vhclsownedgrid.SelectedCells[0].RowIndex;
            DataGridViewRow selectedRow = vhclsownedgrid.Rows[rowIndex];

    
            string vehicleID = selectedRow.Cells["VehicleID"].Value.ToString();
            string vehicleModel = selectedRow.Cells["VehicleModel"].Value.ToString();
            string plateNumber = selectedRow.Cells["PlateNumber"].Value.ToString();

            JobOrder joborder = new JobOrder(vehicleID, vehicleModel, plateNumber);
            joborder.ShowDialog();
        }

        //=======================
        //ADD VEHICLE BUTTON
        //=======================
        private void addvehiclebtn_Click(object sender, EventArgs e)
        {

            if (cxdetailsgrid.SelectedRows.Count == 0 && cxdetailsgrid.Rows.Count > 0)
            {
          
                cxdetailsgrid.Rows[0].Selected = true;
            }
            else if (cxdetailsgrid.Rows.Count == 0)
            {
                MessageBox.Show("Please search for a valid customer first before adding a vehicle.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedCustomerRow = cxdetailsgrid.SelectedRows[0];
            int customerID = Convert.ToInt32(selectedCustomerRow.Cells["CustomerID"].Value);

            using (AddVehicle addForm = new AddVehicle(customerID))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    search_txtbox.Text = addForm.NewPlateNumber;
                    searchbtn_Click(sender, e);
                }
            }
        }




        //======================
        //SEARCH BUTTON
        //======================
        private void searchbtn_Click(object sender, EventArgs e)
        {
            string plateNumberToSearch = search_txtbox.Text.Trim();

            if (string.IsNullOrEmpty(plateNumberToSearch))
            {
                MessageBox.Show("Please enter a plate number to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerQuery = @"
        SELECT c.CustomerID, c.FullName, c.PhoneNumber, c.Address
        FROM CustomerInfo c
        INNER JOIN VehicleInfo v ON c.CustomerID = v.CustomerID
        WHERE v.PlateNumber = @PlateNumber";


            string vehicleQuery = @"
        SELECT VehicleID, CustomerID, VehicleModel, PlateNumber
        FROM VehicleInfo
        WHERE CustomerID = (
            SELECT CustomerID 
            FROM VehicleInfo 
            WHERE PlateNumber = @PlateNumber
        )";

            SqlParameter[] parameters = {
        new SqlParameter("@PlateNumber", plateNumberToSearch)
    };


            DataTable dtCustomer = DatabaseHelper.GetTable(customerQuery, parameters);

  
            if (dtCustomer.Rows.Count == 0)
            {
                MessageBox.Show("No records found for that plate number.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cxdetailsgrid.DataSource = null;
                vhclsownedgrid.DataSource = null;
                return;
            }

     
            DataTable dtVehicle = DatabaseHelper.GetTable(vehicleQuery, parameters);

  
            cxdetailsgrid.DataSource = dtCustomer;
            vhclsownedgrid.DataSource = dtVehicle;


            if (cxdetailsgrid.Rows.Count > 0)
            {
                cxdetailsgrid.ClearSelection();
                cxdetailsgrid.Rows[0].Selected = true;
            }

            SetupCustomerAndVehicleDetailGridStyle();
        }


        private void SetupCustomerAndVehicleDetailGridStyle ()
        {
            cxdetailsgrid.BackgroundColor = Color.White;
            cxdetailsgrid.BorderStyle = BorderStyle.None;
            cxdetailsgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            cxdetailsgrid.RowHeadersVisible = false;
            cxdetailsgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cxdetailsgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            cxdetailsgrid.MultiSelect = false;
            cxdetailsgrid.ReadOnly = true;
            cxdetailsgrid.AllowUserToAddRows = false;
            cxdetailsgrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            cxdetailsgrid.DefaultCellStyle.BackColor = Color.White;
            cxdetailsgrid.DefaultCellStyle.ForeColor = Color.Black;
            cxdetailsgrid.DefaultCellStyle.SelectionBackColor = Color.Black;
            cxdetailsgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            cxdetailsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            cxdetailsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            cxdetailsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            cxdetailsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            cxdetailsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            cxdetailsgrid.EnableHeadersVisualStyles = false;
            cxdetailsgrid.RowTemplate.Height = 40;


            vhclsownedgrid.BackgroundColor = Color.White;
            vhclsownedgrid.BorderStyle = BorderStyle.None;
            vhclsownedgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            vhclsownedgrid.RowHeadersVisible = false;
            vhclsownedgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            vhclsownedgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            vhclsownedgrid.MultiSelect = false;
            vhclsownedgrid.ReadOnly = true;
            vhclsownedgrid.AllowUserToAddRows = false;
            vhclsownedgrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            vhclsownedgrid.DefaultCellStyle.BackColor = Color.White;
            vhclsownedgrid.DefaultCellStyle.ForeColor = Color.Black;
            vhclsownedgrid.DefaultCellStyle.SelectionBackColor = Color.Black;
            vhclsownedgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            vhclsownedgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            vhclsownedgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            vhclsownedgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            vhclsownedgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            vhclsownedgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            vhclsownedgrid.EnableHeadersVisualStyles = false;
            vhclsownedgrid.RowTemplate.Height = 40;
        }



        private void vhclsownedgrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
  
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = vhclsownedgrid.Rows[e.RowIndex];


                int vehicleId = Convert.ToInt32(row.Cells["VehicleID"].Value);
                string vehicleModel = row.Cells["VehicleModel"].Value.ToString();
                string plateNumber = row.Cells["PlateNumber"].Value.ToString();

  
                ViewVehicleHistory historyForm = new ViewVehicleHistory(vehicleId, vehicleModel, plateNumber);
                historyForm.ShowDialog();
            }
        }


        private void reportbtn_Click(object sender, EventArgs e)
        {

            if (cxdetailsgrid.Rows.Count == 0 || cxdetailsgrid.CurrentRow == null)
            {
                MessageBox.Show("Please search and select a customer first before generating a report.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            DataGridViewRow cxRow = cxdetailsgrid.CurrentRow;
            string cxName = cxRow.Cells["FullName"].Value?.ToString() ?? "Unknown";
            string cxPhone = cxRow.Cells["PhoneNumber"].Value?.ToString() ?? "N/A";
            string cxAddress = cxRow.Cells["Address"].Value?.ToString() ?? "N/A";


            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                sfd.FileName = $"ServiceReport_{cxName.Replace(" ", "")}_{DateTime.Now:yyyyMMdd}.pdf";
                sfd.Title = "Save Customer Report";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
     
                        using (PdfWriter writer = new PdfWriter(sfd.FileName))
                        using (PdfDocument pdf = new PdfDocument(writer))
                        using (Document document = new Document(pdf))
                        {
                            iText.Kernel.Font.PdfFont italicFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_OBLIQUE);
                            iText.Kernel.Font.PdfFont boldFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
                            // ==========================================
                            // SECTION 1: HEADER & CUSTOMER PROFILE
                            // ==========================================
                            document.Add(new Paragraph("PRO77 Auto Shop")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(18)
                                .SetFont(boldFont));

                            document.Add(new Paragraph("Customer Service & Billing History")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(12)
                                .SetMarginBottom(20));

       
                            Table cxTable = new Table(new float[] { 1, 3 }).UseAllAvailableWidth().SetMarginBottom(20);

                            cxTable.AddCell(new Cell().Add(new Paragraph("Customer Name:")).SetBorder(Border.NO_BORDER).SetFont(boldFont));
                            cxTable.AddCell(new Cell().Add(new Paragraph(cxName)).SetBorder(Border.NO_BORDER));

                            cxTable.AddCell(new Cell().Add(new Paragraph("Contact:")).SetBorder(Border.NO_BORDER).SetFont(boldFont));
                            cxTable.AddCell(new Cell().Add(new Paragraph(cxPhone)).SetBorder(Border.NO_BORDER));

                            cxTable.AddCell(new Cell().Add(new Paragraph("Address:")).SetBorder(Border.NO_BORDER).SetFont(boldFont));
                            cxTable.AddCell(new Cell().Add(new Paragraph(cxAddress)).SetBorder(Border.NO_BORDER));

                            cxTable.AddCell(new Cell().Add(new Paragraph("Date Generated:")).SetBorder(Border.NO_BORDER).SetFont(boldFont));
                            cxTable.AddCell(new Cell().Add(new Paragraph(DateTime.Now.ToString("MMMM dd, yyyy h:mm tt"))).SetBorder(Border.NO_BORDER));

                            document.Add(cxTable);
                            document.Add(new Paragraph(new string('_', 78)).SetMarginBottom(15));

                            // ==========================================
                            // SECTION 2: VEHICLE & SERVICE LOGS LOOP
                            // ==========================================
                            decimal grandTotal = 0;
                            bool hasAnyFinishedJobs = false;

                            foreach (DataGridViewRow vRow in vhclsownedgrid.Rows)
                            {
                                int vehicleId = Convert.ToInt32(vRow.Cells["VehicleID"].Value);
                                string model = vRow.Cells["VehicleModel"].Value?.ToString() ?? "Unknown Model";
                                string plate = vRow.Cells["PlateNumber"].Value?.ToString() ?? "Unknown Plate";

                                string logQuery = @"
            SELECT s.DateFinished, s.Issue, s.PartsUsed, s.FixedBy, ISNULL(p.TotalAmount, 0) AS TotalAmount
            FROM ServiceLogs s
            LEFT JOIN PaymentLogs p ON s.LogID = p.LogID
            WHERE s.VehicleID = @VehicleID AND s.Status = 'Finished'
            ORDER BY s.DateFinished DESC";

                                SqlParameter[] p = { new SqlParameter("@VehicleID", vehicleId) };
                                DataTable dtLogs = DatabaseHelper.GetTable(logQuery, p);

                                if (dtLogs.Rows.Count > 0)
                                {
                                    hasAnyFinishedJobs = true;
                                    decimal vehicleSubtotal = 0;

                        
                                    document.Add(new Paragraph($"Vehicle: {model} | Plate: {plate}")
                                        .SetFontSize(11)
                                        .SetFont(boldFont)
                                        .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                        .SetPadding(3)
                                        .SetMarginBottom(5));

                                    Table svcTable = new Table(new float[] { 2, 4, 3, 2, 2 }).UseAllAvailableWidth().SetMarginBottom(15);

                                    string[] headers = { "Date Finished", "Service / Issue", "Parts Used", "Mechanic", "Cost" };
                                    foreach (string head in headers)
                                    {
                                        svcTable.AddHeaderCell(new Cell().Add(new Paragraph(head).SetFont(boldFont).SetFontSize(10)));
                                    }

                                    foreach (DataRow logRow in dtLogs.Rows)
                                    {
                                        string dateStr = logRow["DateFinished"] != DBNull.Value
                                            ? Convert.ToDateTime(logRow["DateFinished"]).ToString("MM/dd/yyyy")
                                            : "N/A";

                                        decimal cost = Convert.ToDecimal(logRow["TotalAmount"]);
                                        vehicleSubtotal += cost;

                                        svcTable.AddCell(new Cell().Add(new Paragraph(dateStr).SetFontSize(9)));
                                        svcTable.AddCell(new Cell().Add(new Paragraph(logRow["Issue"].ToString()).SetFontSize(9)));
                                        svcTable.AddCell(new Cell().Add(new Paragraph(logRow["PartsUsed"].ToString()).SetFontSize(9)));
                                        svcTable.AddCell(new Cell().Add(new Paragraph(logRow["FixedBy"].ToString()).SetFontSize(9)));
                                        svcTable.AddCell(new Cell().Add(new Paragraph("PHP " + cost.ToString("N2")).SetFontSize(9).SetTextAlignment(TextAlignment.RIGHT)));
                                    }

                                    Cell blankCells = new Cell(1, 3).SetBorder(Border.NO_BORDER);
                                    svcTable.AddCell(blankCells);
                                    svcTable.AddCell(new Cell().Add(new Paragraph("Subtotal:").SetFont(boldFont).SetFontSize(9).SetTextAlignment(TextAlignment.RIGHT)));
                                    svcTable.AddCell(new Cell().Add(new Paragraph("PHP " + vehicleSubtotal.ToString("N2")).SetFont(boldFont).SetFontSize(9).SetTextAlignment(TextAlignment.RIGHT)));

                                    document.Add(svcTable);
                                    grandTotal += vehicleSubtotal;
                                }
                            }

                            if (!hasAnyFinishedJobs)
                            {
                                document.Add(new Paragraph("No completed service records found for this customer's vehicles.")
                                    .SetFont(italicFont)
                                    .SetMarginBottom(15));
                            }

                            // ==========================================
                            // SECTION 3: SUMMARY & FOOTER
                            // ==========================================
                            document.Add(new Paragraph(new string('_', 78)).SetMarginBottom(5));

                            document.Add(new Paragraph($"GRAND TOTAL: PHP {grandTotal:N2}")
                                .SetTextAlignment(TextAlignment.RIGHT)
                                .SetFontSize(12)
                                .SetFont(boldFont)
                                .SetMarginBottom(30));

                            document.Add(new Paragraph("Generated By: __________________________")
                                .SetFontSize(10)
                                .SetMarginBottom(5));


                            document.Add(new Paragraph("(Authorized Shop Personnel)")
                                .SetFontSize(9)
                                .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY));
                        }

   
                        MessageBox.Show("Report successfully generated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("Cannot overwrite the PDF because it is currently open in another program (like Adobe Acrobat or Edge). Please close it and try again.", "File In Use", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while generating the PDF: " + ex.Message, "Generation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }









        //====================== ACCOUNTS BUTTON ================ ACCOUNTS BUTTON ==================== ACCOUNTS BUTTON ==================
        private void accbtn_Click(object sender, EventArgs e)
        {
            ActiveButton(accbtn);
            ShowPanel(accscontainer);
            LoadUsersToGrid();
            SetupUserGridStyle();
        }


        private void LoadUsersToGrid()
        {
            try
            {
                string query = "SELECT UserID, Username, Password, Role FROM Users WHERE Username <> @CurrentUser";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@CurrentUser", currentUsername?.Trim() ?? "")
                };

                DataTable dt = DatabaseHelper.GetTable(query, parameters);
                usergrid.DataSource = dt;

                if (usergrid.Columns.Count > 0)
                {
                    usergrid.Columns["Password"].Visible = false;
                    usergrid.Columns["UserID"].HeaderText = "User ID";
                    usergrid.Columns["Username"].HeaderText = "Username";
                    usergrid.Columns["Role"].HeaderText = "Role";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupUserGridStyle()
        {
            usergrid.BackgroundColor = Color.White;
            usergrid.BorderStyle = BorderStyle.None;
            usergrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            usergrid.RowHeadersVisible = false;
            usergrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usergrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usergrid.MultiSelect = false;
            usergrid.ReadOnly = true;
            usergrid.AllowUserToAddRows = false;
            usergrid.DefaultCellStyle.Font = new Font("Candara", 12, FontStyle.Regular);
            usergrid.DefaultCellStyle.BackColor = Color.White;
            usergrid.DefaultCellStyle.ForeColor = Color.Black;
            usergrid.DefaultCellStyle.SelectionBackColor = Color.Black;
            usergrid.DefaultCellStyle.SelectionForeColor = Color.White;
            usergrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 13, FontStyle.Bold);
            usergrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            usergrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            usergrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            usergrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            usergrid.EnableHeadersVisualStyles = false;
            usergrid.RowTemplate.Height = 40;
        }


        private void edituserbtn_Click(object sender, EventArgs e)
        {
            if (usergrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = usergrid.SelectedRows[0];

    
            int userId = Convert.ToInt32(selectedRow.Cells["UserID"].Value);
            string username = selectedRow.Cells["Username"].Value?.ToString() ?? "";
            string password = selectedRow.Cells["Password"].Value?.ToString() ?? "";
            string role = selectedRow.Cells["Role"].Value?.ToString() ?? "";

            using (EditUser editForm = new EditUser(userId, username, password, role))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsersToGrid();
                }
            }
        }

        private void deleteuserbtn_Click(object sender, EventArgs e)
        {
            if (usergrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = usergrid.SelectedRows[0];
            int userId = Convert.ToInt32(selectedRow.Cells["UserID"].Value);
            string role = selectedRow.Cells["Role"].Value?.ToString() ?? "";
            string username = selectedRow.Cells["Username"].Value?.ToString() ?? "";


            if (role.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Administrator accounts cannot be deleted from the system.", "Action Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

           
            DialogResult result = MessageBox.Show($"Are you sure you want to permanently delete the user '{username}'?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string deleteQuery = "DELETE FROM Users WHERE UserID = @UserID";
                    SqlParameter[] parameters = {
                        new SqlParameter("@UserID", userId)
                    };

                    int rowsAffected = DatabaseHelper.ExecuteQuery(deleteQuery, parameters);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersToGrid();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete user. The record may have already been removed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void adduserbtn_Click(object sender, EventArgs e)
        {
            AddUser adduser = new AddUser();
            adduser.ShowDialog();
       
            RefreshAllGrids();
            
        }

















        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dungeonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        

        private void rgstrcontainer_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void dungeonTextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void rgstrnewcontainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rgstrvhclcancelbtn_Click(object sender, EventArgs e)
        {

        }

        private void foxLabel3_Click(object sender, EventArgs e)
        {

        }

        private void foxBigLabel8_Click(object sender, EventArgs e)
        {

        }

        private void searchresultscontainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void rgstrnewlabel_Click(object sender, EventArgs e)
        {

        }

        private void vhclsownedgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
