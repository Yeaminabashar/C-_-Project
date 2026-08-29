using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Movie_Theater_Management_System
{
    public partial class Booking_Ticket : Form
    {
        private CustomerDashboard cd;
        DataAccess Da = new DataAccess();

        public Booking_Ticket()
        {
            InitializeComponent();
        }

        public Booking_Ticket(CustomerDashboard cd)
        {
            InitializeComponent();
            this.cd = cd;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();

            if (cd != null)
            {
                cd.Show();
            }
            else
            {
                new CustomerDashboard().Show();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 🔥 Auto Booking ID generate
            string bookingId = "B" + DateTime.Now.Ticks.ToString().Substring(10);

            // validation
            if (cmbTicketStatus.SelectedItem == null)
            {
                MessageBox.Show("Select Ticket Status!");
                return;
            }

            // query
            string query = "INSERT INTO BookingTicket VALUES('" +
                bookingId + "','" +
                txtUserID.Text + "','" +
                txtShowID.Text + "','" +
                txtSeatID.Text + "','" +
                dtpBookingDate.Value.ToString("yyyy-MM-dd") + "','" +
                txtQuantity.Text + "','" +
                txtTotalPrice.Text + "','" +
                cmbTicketStatus.SelectedItem.ToString() + "')";

            try
            {
                // execute (তোর DataAccess class use কর)
                DataAccess da = new DataAccess();
                da.ExecuteQuery(query);

                MessageBox.Show("Booking Added Successfully!");

                txtBookingID.Text = bookingId;

                // 🔥 ADD THIS LINE
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void Booking_Ticket_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvBookingTicket.DataSource = Da.ExecuteQuery("SELECT * FROM BookingTicket");
        }

        private void dgvBookingTicket_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvBookingTicket.Rows[e.RowIndex];

                txtBookingID.Text = row.Cells["BookingID"].Value?.ToString();
                txtUserID.Text = row.Cells["UserID"].Value?.ToString();
                txtShowID.Text = row.Cells["ShowID"].Value?.ToString();
                txtSeatID.Text = row.Cells["SeatID"].Value?.ToString();
                dtpBookingDate.Value = Convert.ToDateTime(row.Cells["BookingDate"].Value);
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString();
                txtTotalPrice.Text = row.Cells["TotalPrice"].Value?.ToString();
                cmbTicketStatus.Text = row.Cells["Ticket_Status"].Value?.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string sql = @"UPDATE BookingTicket SET
            UserID='" + txtUserID.Text + @"',
            ShowID='" + txtShowID.Text + @"',
            SeatID='" + txtSeatID.Text + @"',
            BookingDate='" + dtpBookingDate.Value.ToString("yyyy-MM-dd") + @"',
            Quantity='" + txtQuantity.Text + @"',
            TotalPrice='" + txtTotalPrice.Text + @"',
            Ticket_Status='" + cmbTicketStatus.Text + @"'
            WHERE BookingID='" + txtBookingID.Text + "'";

            Da.ExecuteDML(sql);

            MessageBox.Show("Updated!");
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBookingTicket.CurrentRow != null)
            {
                string id = dgvBookingTicket.CurrentRow.Cells["BookingID"].Value.ToString();

                string sql = "DELETE FROM BookingTicket WHERE BookingID='" + id + "'";
                Da.ExecuteDML(sql);

                MessageBox.Show("Deleted!");
                LoadData();
            }
        }
        private void ClearAll()
        {
            txtBookingID.Clear();
            txtUserID.Clear();
            txtShowID.Clear();
            txtSeatID.Clear();
            txtQuantity.Clear();
            txtTotalPrice.Clear();
            cmbTicketStatus.SelectedIndex = -1;
            dtpBookingDate.Value = DateTime.Now;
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
                return;

            string column = cmbSearchBy.SelectedItem.ToString();
            string value = txtSearch.Text;

            string sql = $"SELECT * FROM BookingTicket WHERE {column} LIKE '%{value}%'";
            dgvBookingTicket.DataSource = Da.ExecuteQuery(sql);
        }
    }
}