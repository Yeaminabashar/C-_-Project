using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Movie_Theater_Management_System
{
    public partial class Manage_Shows : Form
    {
       

        DataAccess Da = new DataAccess();
        public Manage_Shows()
        {
            InitializeComponent();
            
        }




        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadData();
                return;
            }

            if (cmbSearchBy.SelectedItem == null)
                return;

            string column = cmbSearchBy.SelectedItem.ToString();
            string value = txtSearch.Text;

            string sql = $"SELECT * FROM ManageShows WHERE {column} LIKE '%{value}%'";
            dgvManageShows.DataSource = Da.ExecuteQuery(sql);

        }

        private void ManageShows_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvManageShows.AutoGenerateColumns = true;
            dgvManageShows.DataSource = Da.ExecuteQuery("SELECT * FROM ManageShows");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO ManageShows 
                        (ShowID, MovieID, ShowDate, ShowTime, 
                         S_HallNo, S_Price, S_TotalSeats, S_AvailableSeats)
                        VALUES (
                        '" + txtShowID.Text + @"',
                        '" + txtMovieID.Text + @"',
                        '" + dtpShowDate.Value.ToString("yyyy-MM-dd") + @"',
                        '" + dtpShowTime.Value.ToString("HH:mm:ss") + @"',
                        '" + cmbSHallNo.Text + @"',
                        '" + txtSPrice.Text + @"',
                        '" + txtSTotalSeats.Text + @"',
                        '" + txtSAvailableSeats.Text + @"')";

            Da.ExecuteDML(sql);

            MessageBox.Show("Inserted!");
            LoadData();
            ClearAll();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string sql = @"UPDATE ManageShows SET 
                        MovieID='" + txtMovieID.Text + @"',
                        ShowDate='" + dtpShowDate.Value.ToString("yyyy-MM-dd") + @"',
                        ShowTime='" + dtpShowTime.Value.ToString("HH:mm:ss") + @"',
                        S_HallNo='" + cmbSHallNo.Text + @"',
                        S_Price='" + txtSPrice.Text + @"',
                        S_TotalSeats='" + txtSTotalSeats.Text + @"',
                        S_AvailableSeats='" + txtSAvailableSeats.Text + @"'
                        WHERE ShowID='" + txtShowID.Text + "'";

            Da.ExecuteDML(sql);

            MessageBox.Show("Updated!");
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvManageShows.CurrentRow != null)
            {
                string id = dgvManageShows.CurrentRow.Cells["ShowID"].Value.ToString();

                string sql = "DELETE FROM ManageShows WHERE ShowID='" + id + "'";
                Da.ExecuteDML(sql);

                MessageBox.Show("Deleted!");
                LoadData();
            }
        }

        private void dgvManageShows_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvManageShows.Rows[e.RowIndex];

                txtShowID.Text = row.Cells["ShowID"].Value?.ToString();
                txtMovieID.Text = row.Cells["MovieID"].Value?.ToString();
                dtpShowDate.Value = Convert.ToDateTime(row.Cells["ShowDate"].Value);
                dtpShowTime.Value = Convert.ToDateTime(row.Cells["ShowTime"].Value);
                cmbSHallNo.Text = row.Cells["S_HallNo"].Value?.ToString();
                txtSPrice.Text = row.Cells["S_Price"].Value?.ToString();
                txtSTotalSeats.Text = row.Cells["S_TotalSeats"].Value?.ToString();
                txtSAvailableSeats.Text = row.Cells["S_AvailableSeats"].Value?.ToString();
            }
        }

        private void ClearAll()
        {
            txtShowID.Clear();
            txtMovieID.Clear();
            cmbSHallNo.SelectedIndex = -1;
            txtSPrice.Clear();
            txtSTotalSeats.Clear();
            txtSAvailableSeats.Clear();
            dtpShowDate.Value = DateTime.Now;
            dtpShowTime.Value = DateTime.Now;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();

            this.Hide();
        }
    }
}
