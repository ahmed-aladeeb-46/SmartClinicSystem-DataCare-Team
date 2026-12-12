using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinicSystem
{
    public partial class DoctorsForm : Form
    {
        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtSpec = new TextBox();
        private TextBox txtSearch = new TextBox();
        private ListBox lstDoctors = new ListBox();

        public DoctorsForm()
        {
            InitializeComponent();
            SetupUI();
            RefreshDoctors();
        }

        private void SetupUI()
        {
            Text = "Doctors Directory (Binary Search Tree - Ordered by ID)";
            Size = new Size(670, 430);
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label { Text = "ID:", Location = new Point(20, 22), AutoSize = true });
            txtId.Location = new Point(55, 19); txtId.Width = 55; Controls.Add(txtId);

            Controls.Add(new Label { Text = "Doctor Name:", Location = new Point(125, 22), AutoSize = true });
            txtName.Location = new Point(240, 19); txtName.Width = 145; Controls.Add(txtName);

            Controls.Add(new Label { Text = "Specialty:", Location = new Point(400, 22), AutoSize = true });
            txtSpec.Location = new Point(485, 19); txtSpec.Width = 145; Controls.Add(txtSpec);

            Button btnAdd = new Button { Text = "Add Doctor (Insert)", Location = new Point(20, 55), Width = 160, Height = 30 };
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            Controls.Add(new Label { Text = "Search by ID:", Location = new Point(205, 62), AutoSize = true });
            txtSearch.Location = new Point(315, 59); txtSearch.Width = 180; Controls.Add(txtSearch);

            Button btnSearch = new Button { Text = "Search", Location = new Point(510, 57), Width = 120, Height = 28 };
            btnSearch.Click += BtnSearch_Click;
            Controls.Add(btnSearch);

            lstDoctors.Location = new Point(20, 105);
            lstDoctors.Size = new Size(610, 260);
            Controls.Add(lstDoctors);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSpec.Text))
            {
                MessageBox.Show("Please enter a valid Doctor ID, Name, and Specialty.");
                return;
            }

            if (DataStore.Doctors.Search(id) != null)
            {
                MessageBox.Show("Doctor ID already exists!");
                return;
            }

            DataStore.Doctors.Insert(new Doctor(id, txtName.Text.Trim(), txtSpec.Text.Trim()));
            txtId.Clear(); txtName.Clear(); txtSpec.Clear();
            RefreshDoctors();
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtSearch.Text.Trim(), out int searchId))
            {
                MessageBox.Show("Please enter a valid numeric ID to search.");
                return;
            }

            Doctor? found = DataStore.Doctors.Search(searchId);
            if (found == null)
                MessageBox.Show("Doctor not found in the tree.");
            else
                MessageBox.Show($"Found: {found.Name} | Specialty: {found.Specialty} | ID: {found.Id}");
        }

        private void RefreshDoctors()
        {
            lstDoctors.Items.Clear();
            DataStore.Doctors.InOrder(d =>
            {
                lstDoctors.Items.Add($"ID: {d.Id} - {d.Name} (Specialty: {d.Specialty})");
            });
        }
    }
}