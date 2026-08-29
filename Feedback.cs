using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Movie_Theater_Management_System
{
    public partial class Feedback : Form
    {
        private CustomerDashboard cd;
        DataAccess Da = new DataAccess();


        public Feedback()
        {
            InitializeComponent();
        }

        public Feedback(CustomerDashboard cd)
        {
            InitializeComponent();
            this.cd = cd;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO AudienceFeedback
                        (FeedbackID, UserID, MovieID, F_Rating, F_Comment, F_ReviewDate)
                        VALUES (
                        '" + txtFeedbackID.Text + @"',
                        '" + txtUserID.Text + @"',
                        '" + txtMovieID.Text + @"',
                        '" + txtFRating.Text + @"',
                        '" + txtFComment.Text + @"',
                        '" + dtpFReviewDate.Value.ToString("yyyy-MM-dd") + @"')";

            Da.ExecuteDML(sql);

            MessageBox.Show("Inserted Successfully!");
            LoadData();
            ClearAll();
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

        private void Feedback_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvAudienceFeedback.AutoGenerateColumns = true;
            dgvAudienceFeedback.DataSource = Da.ExecuteQuery("SELECT * FROM AudienceFeedback");
        }

        private void dgvAudienceFeedback_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAudienceFeedback.Rows[e.RowIndex];

                txtFeedbackID.Text = row.Cells["FeedbackID"].Value?.ToString();
                txtUserID.Text = row.Cells["UserID"].Value?.ToString();
                txtMovieID.Text = row.Cells["MovieID"].Value?.ToString();
                txtFRating.Text = row.Cells["F_Rating"].Value?.ToString();
                txtFComment.Text = row.Cells["F_Comment"].Value?.ToString();
                dtpFReviewDate.Value = Convert.ToDateTime(row.Cells["F_ReviewDate"].Value);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            txtFeedbackID.Clear();
            txtUserID.Clear();
            txtMovieID.Clear();
            txtFRating.Clear();
            txtFComment.Clear();
            txtSearch.Clear();
            cmbSearchBy.SelectedIndex = -1;
            dtpFReviewDate.Value = DateTime.Now;
        }

        private void txtSearch_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string sql = @"UPDATE AudienceFeedback SET
                        UserID='" + txtUserID.Text + @"',
                        MovieID='" + txtMovieID.Text + @"',
                        F_Rating='" + txtFRating.Text + @"',
                        F_Comment='" + txtFComment.Text + @"',
                        F_ReviewDate='" + dtpFReviewDate.Value.ToString("yyyy-MM-dd") + @"'
                        WHERE FeedbackID='" + txtFeedbackID.Text + "'";

            Da.ExecuteDML(sql);

            MessageBox.Show("Updated Successfully!");
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAudienceFeedback.CurrentRow != null)
            {
                string id = dgvAudienceFeedback.CurrentRow.Cells["FeedbackID"].Value.ToString();

                string sql = "DELETE FROM AudienceFeedback WHERE FeedbackID='" + id + "'";
                Da.ExecuteDML(sql);

                MessageBox.Show("Deleted Successfully!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Select a row first!");
            }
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

            string sql = $"SELECT * FROM AudienceFeedback WHERE {column} LIKE '%{value}%'";
            dgvAudienceFeedback.DataSource = Da.ExecuteQuery(sql);
        }
    }
}
