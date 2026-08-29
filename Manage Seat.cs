using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Movie_Theater_Management_System
{
    public partial class Manage_Seat : Form
    {
        private Admin_Dashboard ad;
        DataAccess Da = new DataAccess();
        public Manage_Seat()
        {
            InitializeComponent();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO ManageSeat 
                        (SeatID, ShowID, SeatNumber, SeatType, Seat_Status)
                        VALUES (
                        '" + txtSeatID.Text + @"',
                        '" + txtShowID.Text + @"',
                        '" + txtSeatNumber.Text + @"',
                        '" + cmbSeatType.Text + @"',
                        '" + cmbSeatStatus.Text + @"')";

            Da.ExecuteDML(sql);

            MessageBox.Show("Inserted!");
            LoadData();
            ClearAll();
        }

        private void Manage_Seat_Load(object sender, EventArgs e)
        {
            LoadData();


        }

        private void LoadData(string sql = "SELECT * FROM ManageSeat")
        {
            dgvManageSeat.AutoGenerateColumns = true;
            dgvManageSeat.DataSource = Da.ExecuteQuery(sql);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string sql = @"UPDATE ManageSeat SET
                        ShowID='" + txtShowID.Text + @"',
                        SeatNumber='" + txtSeatNumber.Text + @"',
                        SeatType='" + cmbSeatType.Text + @"',
                        Seat_Status='" + cmbSeatStatus.Text + @"'
                        WHERE SeatID='" + txtSeatID.Text + "'";

            Da.ExecuteDML(sql);

            MessageBox.Show("Updated!");
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvManageSeat.CurrentRow != null)
            {
                string id = dgvManageSeat.CurrentRow.Cells["SeatID"].Value.ToString();

                string sql = "DELETE FROM ManageSeat WHERE SeatID='" + id + "'";
                Da.ExecuteDML(sql);

                MessageBox.Show("Deleted!");
                LoadData();
            }
        }

        private void dgvManageSeat_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvManageSeat.Rows[e.RowIndex];

                txtSeatID.Text = row.Cells["SeatID"].Value?.ToString();
                txtShowID.Text = row.Cells["ShowID"].Value?.ToString();
                txtSeatNumber.Text = row.Cells["SeatNumber"].Value?.ToString();
                cmbSeatType.Text = row.Cells["SeatType"].Value?.ToString();
                cmbSeatStatus.Text = row.Cells["Seat_Status"].Value?.ToString();
            }
        }

        private void ClearAll()
        {
            txtSeatID.Clear();
            txtShowID.Clear();
            txtSeatNumber.Clear();
            cmbSeatType.SelectedIndex = -1;
            cmbSeatStatus.SelectedIndex = -1;
            txtSearch.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadData();
                return;
            }

            if (cmbSearchBy.SelectedItem == null)
            {
                MessageBox.Show("Select SearchBy first!");
                return;
            }

            string column = cmbSearchBy.SelectedItem.ToString();
            string value = txtSearch.Text;

            string sql = $"SELECT * FROM ManageSeat WHERE {column} LIKE '%{value}%'";
            LoadData(sql);

        }

        private void btnX_Click(object sender, EventArgs e)
        {
            new Admin_Dashboard().Show();
            this.Close();
        }

        private void txtSearch_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
