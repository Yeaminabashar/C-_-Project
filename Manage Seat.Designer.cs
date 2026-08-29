namespace Movie_Theater_Management_System
{
    partial class Manage_Seat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbSearchBy = new ComboBox();
            cmbSeatType = new ComboBox();
            txtSearch = new MaskedTextBox();
            lblSearch = new Label();
            lblSearchBy = new Label();
            btnClear = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            lblSeatType = new Label();
            txtSeatNumber = new MaskedTextBox();
            lblSeatNumber = new Label();
            txtShowID = new MaskedTextBox();
            lblShowID = new Label();
            lblSeatID = new Label();
            lblManageSeat = new Label();
            dgvManageSeat = new DataGridView();
            lblSeatStatus = new Label();
            txtSeatID = new MaskedTextBox();
            cmbSeatStatus = new ComboBox();
            btnX = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvManageSeat).BeginInit();
            SuspendLayout();
            // 
            // cmbSearchBy
            // 
            cmbSearchBy.FormattingEnabled = true;
            cmbSearchBy.Items.AddRange(new object[] { "SeatID", "ShowID", "SeatNumber", "SeatType", "Seat_Status" });
            cmbSearchBy.Location = new Point(626, 230);
            cmbSearchBy.Name = "cmbSearchBy";
            cmbSearchBy.Size = new Size(213, 28);
            cmbSearchBy.TabIndex = 50;
            // 
            // cmbSeatType
            // 
            cmbSeatType.FormattingEnabled = true;
            cmbSeatType.Items.AddRange(new object[] { "Regular", "Premium", "VIP", "Couple" });
            cmbSeatType.Location = new Point(237, 288);
            cmbSeatType.Name = "cmbSeatType";
            cmbSeatType.Size = new Size(213, 28);
            cmbSeatType.TabIndex = 49;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(626, 276);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(213, 27);
            txtSearch.TabIndex = 47;
            txtSearch.MaskInputRejected += txtSearch_MaskInputRejected;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(505, 280);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(72, 23);
            lblSearch.TabIndex = 46;
            lblSearch.Text = "Search";
            // 
            // lblSearchBy
            // 
            lblSearchBy.AutoSize = true;
            lblSearchBy.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchBy.Location = new Point(505, 230);
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new Size(96, 23);
            lblSearchBy.TabIndex = 45;
            lblSearchBy.Text = "SearchBy";
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(745, 159);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 42);
            btnClear.TabIndex = 44;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(605, 163);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 42);
            btnUpdate.TabIndex = 43;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(745, 109);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 42);
            btnDelete.TabIndex = 42;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(605, 109);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 42);
            btnAdd.TabIndex = 41;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblSeatType
            // 
            lblSeatType.AutoSize = true;
            lblSeatType.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatType.Location = new Point(91, 288);
            lblSeatType.Name = "lblSeatType";
            lblSeatType.Size = new Size(96, 23);
            lblSeatType.TabIndex = 40;
            lblSeatType.Text = "SeatType";
            // 
            // txtSeatNumber
            // 
            txtSeatNumber.Location = new Point(237, 230);
            txtSeatNumber.Name = "txtSeatNumber";
            txtSeatNumber.Size = new Size(213, 27);
            txtSeatNumber.TabIndex = 39;
            // 
            // lblSeatNumber
            // 
            lblSeatNumber.AutoSize = true;
            lblSeatNumber.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatNumber.Location = new Point(91, 234);
            lblSeatNumber.Name = "lblSeatNumber";
            lblSeatNumber.Size = new Size(125, 23);
            lblSeatNumber.TabIndex = 38;
            lblSeatNumber.Text = "SeatNumber";
            // 
            // txtShowID
            // 
            txtShowID.Location = new Point(237, 171);
            txtShowID.Name = "txtShowID";
            txtShowID.Size = new Size(213, 27);
            txtShowID.TabIndex = 37;
            // 
            // lblShowID
            // 
            lblShowID.AutoSize = true;
            lblShowID.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShowID.Location = new Point(91, 175);
            lblShowID.Name = "lblShowID";
            lblShowID.Size = new Size(80, 23);
            lblShowID.TabIndex = 36;
            lblShowID.Text = "ShowID";
            // 
            // lblSeatID
            // 
            lblSeatID.AutoSize = true;
            lblSeatID.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatID.Location = new Point(91, 123);
            lblSeatID.Name = "lblSeatID";
            lblSeatID.Size = new Size(70, 23);
            lblSeatID.TabIndex = 35;
            lblSeatID.Text = "SeatID";
            // 
            // lblManageSeat
            // 
            lblManageSeat.AutoSize = true;
            lblManageSeat.Font = new Font("Britannic Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManageSeat.Location = new Point(351, 31);
            lblManageSeat.Name = "lblManageSeat";
            lblManageSeat.Size = new Size(207, 37);
            lblManageSeat.TabIndex = 33;
            lblManageSeat.Text = "Manage Seat";
            // 
            // dgvManageSeat
            // 
            dgvManageSeat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvManageSeat.Location = new Point(0, 397);
            dgvManageSeat.Name = "dgvManageSeat";
            dgvManageSeat.RowHeadersWidth = 51;
            dgvManageSeat.Size = new Size(914, 176);
            dgvManageSeat.TabIndex = 51;
            dgvManageSeat.CellDoubleClick += dgvManageSeat_CellDoubleClick;
            // 
            // lblSeatStatus
            // 
            lblSeatStatus.AutoSize = true;
            lblSeatStatus.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatStatus.Location = new Point(91, 341);
            lblSeatStatus.Name = "lblSeatStatus";
            lblSeatStatus.Size = new Size(112, 23);
            lblSeatStatus.TabIndex = 52;
            lblSeatStatus.Text = "Seat_Status";
            // 
            // txtSeatID
            // 
            txtSeatID.Location = new Point(237, 119);
            txtSeatID.Name = "txtSeatID";
            txtSeatID.Size = new Size(213, 27);
            txtSeatID.TabIndex = 54;
            // 
            // cmbSeatStatus
            // 
            cmbSeatStatus.FormattingEnabled = true;
            cmbSeatStatus.Items.AddRange(new object[] { "Available", "Booked", "Reserved", "Maintenance" });
            cmbSeatStatus.Location = new Point(237, 341);
            cmbSeatStatus.Name = "cmbSeatStatus";
            cmbSeatStatus.Size = new Size(213, 28);
            cmbSeatStatus.TabIndex = 55;
            // 
            // btnX
            // 
            btnX.BackColor = Color.Red;
            btnX.Font = new Font("Arial Rounded MT Bold", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnX.ForeColor = Color.Transparent;
            btnX.Location = new Point(832, -5);
            btnX.Name = "btnX";
            btnX.Size = new Size(84, 44);
            btnX.TabIndex = 69;
            btnX.Text = "X";
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += btnX_Click;
            // 
            // Manage_Seat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(913, 574);
            Controls.Add(btnX);
            Controls.Add(cmbSeatStatus);
            Controls.Add(txtSeatID);
            Controls.Add(lblSeatStatus);
            Controls.Add(dgvManageSeat);
            Controls.Add(cmbSearchBy);
            Controls.Add(cmbSeatType);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSearchBy);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblSeatType);
            Controls.Add(txtSeatNumber);
            Controls.Add(lblSeatNumber);
            Controls.Add(txtShowID);
            Controls.Add(lblShowID);
            Controls.Add(lblSeatID);
            Controls.Add(lblManageSeat);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Manage_Seat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage_Seat";
            Load += Manage_Seat_Load;
            ((System.ComponentModel.ISupportInitialize)dgvManageSeat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSearchBy;
        private ComboBox cmbSeatType;
        private MaskedTextBox txtSearch;
        private Label lblSearch;
        private Label lblSearchBy;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private Label lblSeatType;
        private MaskedTextBox txtSeatNumber;
        private Label lblSeatNumber;
        private MaskedTextBox txtShowID;
        private Label lblShowID;
        private Label lblSeatID;
        private Label lblManageSeat;
        private DataGridView dgvManageSeat;
        private Label lblSeatStatus;
        private MaskedTextBox txtSeatID;
        private ComboBox cmbSeatStatus;
        private Button btnX;
    }
}