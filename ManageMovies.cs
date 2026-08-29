using Movie_Theater_Management_System;
using System;
using System.Data;
using System.Windows.Forms;

namespace Movie_Theater_Management_System
{
    public partial class ManageMovies : Form
    {
        private Admin_Dashboard ad;

        DataAccess Da = new DataAccess();

        public ManageMovies(Admin_Dashboard ad)
        {

            InitializeComponent();
            this.ad = ad;
            this.Load += ManageMovies_Load;

        }

        private void ManageMovies_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvManageMovies.AutoGenerateColumns = true;

            dgvManageMovies.DataSource = null;
            dgvManageMovies.DataSource = Da.ExecuteQuery("SELECT * FROM ManageMovies");
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO ManageMovies 
                        (MovieID, M_Title, M_Genre, M_Duration, M_ReleaseDate, 
                         M_Language, M_Rating, M_PosterPath, M_Status)
                        VALUES (
                        '" + txtMovieID.Text + @"',
                        '" + txtMTitle.Text + @"',
                        '" + cmbMGenre.Text + @"',
                        '" + txtMDuration.Text + @"',
                        '" + dtpMReleaseDate.Value.ToString("yyyy-MM-dd") + @"',
                        '" + cmbMLanguage.Text + @"',
                        '" + txtMRating.Text + @"',
                        '" + txtMPosterPath.Text + @"',
                        '" + cmbMStatus.Text + @"')";

            Da.ExecuteDML(sql);

            MessageBox.Show("Inserted!");
            LoadData();
            ClearAll();
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }


        private void btnDelete_Click(object sender, EventArgs e)
        {


        }


        private void dgvManageMovies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvManageMovies.Rows[e.RowIndex];

                txtMovieID.Text = row.Cells["MovieID"].Value?.ToString();
                txtMTitle.Text = row.Cells["M_Title"].Value?.ToString();
                cmbMGenre.Text = row.Cells["M_Genre"].Value?.ToString();
                txtMDuration.Text = row.Cells["M_Duration"].Value?.ToString();
                dtpMReleaseDate.Value = Convert.ToDateTime(row.Cells["M_ReleaseDate"].Value);
                cmbMLanguage.Text = row.Cells["M_Language"].Value?.ToString();
                txtMRating.Text = row.Cells["M_Rating"].Value?.ToString();
                txtMPosterPath.Text = row.Cells["M_PosterPath"].Value?.ToString();
                cmbMStatus.Text = row.Cells["M_Status"].Value?.ToString();
            }
        }

        private void ClearAll()
        {
            txtMovieID.Clear();
            txtMTitle.Clear();
            cmbMGenre.SelectedIndex = -1;
            txtMDuration.Clear();
            dtpMReleaseDate.Value = DateTime.Now;
            cmbMLanguage.SelectedIndex = -1;
            txtMRating.Clear();
            txtMPosterPath.Clear();
            cmbMStatus.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void lblX_Click(object sender, EventArgs e)
        {
            this.Hide();
            ad.Show();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtMPosterPath.Text = ofd.FileName;
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string sql = @"UPDATE ManageMovies SET 
                        M_Title='" + txtMTitle.Text + @"',
                        M_Genre='" + cmbMGenre.Text + @"',
                        M_Duration='" + txtMDuration.Text + @"',
                        M_ReleaseDate='" + dtpMReleaseDate.Value.ToString("yyyy-MM-dd") + @"',
                        M_Language='" + cmbMLanguage.Text + @"',
                        M_Rating='" + txtMRating.Text + @"',
                        M_PosterPath='" + txtMPosterPath.Text + @"',
                        M_Status='" + cmbMStatus.Text + @"'
                        WHERE MovieID='" + txtMovieID.Text + "'";

            Da.ExecuteDML(sql);

            MessageBox.Show("Updated!");
            LoadData();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvManageMovies.CurrentRow != null)
            {
                string id = dgvManageMovies.CurrentRow.Cells["MovieID"].Value.ToString();

                string sql = "DELETE FROM ManageMovies WHERE MovieID='" + id + "'";
                Da.ExecuteDML(sql);

                MessageBox.Show("Deleted!");
                LoadData();
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearAll();
        }




        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadData();
                return;
            }

            if (cmbSearchBy.SelectedItem == null)
            {
                return;
            }

            string column = cmbSearchBy.SelectedItem.ToString();
            string value = txtSearch.Text;

            string sql = $"SELECT * FROM ManageMovies WHERE {column} LIKE '%{value}%'";

            dgvManageMovies.DataSource = Da.ExecuteQuery(sql);
        }

        private void txtSearch_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}