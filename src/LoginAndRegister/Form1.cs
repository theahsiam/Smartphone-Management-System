using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class Form1 : Form
    {
        private readonly Smartphone smartphone = new Smartphone();
        private readonly string currentUser;

        public Form1() : this(Environment.UserName)
        {
        }

        public Form1(string currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSmartphones();
        }

        private void LoadSmartphones()
        {
            try
            {
                dgvSmartphones.DataSource = smartphone.GetSmartphones();
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private bool TryReadInputs(bool requireAllFields)
        {
            smartphone.PhoneId = txtPhoneId.Text.Trim();
            if (smartphone.PhoneId.Length == 0)
            {
                MessageBox.Show("Please enter a Phone ID.", "Smartphone Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneId.Focus();
                return false;
            }
            if (!requireAllFields)
                return true;

            smartphone.Brand = txtBrand.Text.Trim();
            smartphone.Model = txtModel.Text.Trim();
            if (smartphone.Brand.Length == 0 || smartphone.Model.Length == 0)
            {
                MessageBox.Show("Brand and Model are required.", "Smartphone Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid, non-negative price.", "Smartphone Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }
            smartphone.Price = price;
            smartphone.OperatingSystem = cboOS.SelectedItem == null ? null : cboOS.SelectedItem.ToString();
            smartphone.CreatedBy = currentUser;
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(true)) return;
            try
            {
                var success = smartphone.InsertSmartphone(smartphone);
                LoadSmartphones();
                ClearControls();
                MessageBox.Show(success ? "Smartphone has been added successfully" : "Error occurred. Please try again...");
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show("A smartphone with this Phone ID already exists.", "Smartphone Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(true)) return;
            try
            {
                var success = smartphone.UpdateSmartphone(smartphone);
                LoadSmartphones();
                ClearControls();
                MessageBox.Show(success ? "Smartphone has been updated successfully" : "No smartphone found with that Phone ID.");
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(false)) return;
            if (MessageBox.Show("Delete smartphone '" + smartphone.PhoneId + "'?", "Smartphone Management System",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                var success = smartphone.DeleteSmartphone(smartphone);
                LoadSmartphones();
                ClearControls();
                MessageBox.Show(success ? "Smartphone has been deleted successfully" : "No smartphone found with that Phone ID.");
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void ClearControls()
        {
            txtPhoneId.Text = "";
            txtBrand.Text = "";
            txtModel.Text = "";
            txtPrice.Text = "";
            cboOS.SelectedIndex = -1;
        }

        private void dgvSmartphones_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSmartphones.Rows[e.RowIndex];
            if (row.IsNewRow) return;
            txtPhoneId.Text = Convert.ToString(row.Cells[0].Value);
            txtBrand.Text = Convert.ToString(row.Cells[1].Value);
            txtModel.Text = Convert.ToString(row.Cells[2].Value);
            txtPrice.Text = Convert.ToString(row.Cells[3].Value);
            cboOS.SelectedItem = Convert.ToString(row.Cells[4].Value);
        }

        private static void ShowDbError(SqlException ex)
        {
            MessageBox.Show("Database error: " + ex.Message, "Smartphone Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
