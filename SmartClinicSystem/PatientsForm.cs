using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinicSystem
{
    public partial class PatientsForm : Form
    {
        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtAge = new TextBox();
        private TextBox txtPhone = new TextBox();
        private TextBox txtSearch = new TextBox();
        private DataGridView dgvPatients = new DataGridView();

        public PatientsForm()
        {
            InitializeComponent();
            SetupUI();
            RefreshGrid();
        }

        private void SetupUI()
        {
            Text = "Patients Record (Linked List)";
            Size = new Size(760, 480);
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label { Text = "Patient ID:", Location = new Point(20, 20), AutoSize = true });
            txtId.Location = new Point(105, 17); txtId.Width = 100; Controls.Add(txtId);

            Controls.Add(new Label { Text = "Name:", Location = new Point(225, 20), AutoSize = true });
            txtName.Location = new Point(275, 17); txtName.Width = 180; Controls.Add(txtName);

            Controls.Add(new Label { Text = "Age:", Location = new Point(475, 20), AutoSize = true });
            txtAge.Location = new Point(515, 17); txtAge.Width = 70; Controls.Add(txtAge);

            Controls.Add(new Label { Text = "Phone:", Location = new Point(20, 55), AutoSize = true });
            txtPhone.Location = new Point(105, 52); txtPhone.Width = 150; Controls.Add(txtPhone);

            Button btnAdd = new Button { Text = "Add Patient", Location = new Point(275, 50), Width = 120, Height = 30 };
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            Button btnDelete = new Button { Text = "Delete by ID", Location = new Point(410, 50), Width = 120, Height = 30 };
            btnDelete.Click += BtnDelete_Click;
            Controls.Add(btnDelete);

            Controls.Add(new Label { Text = "Search by Name:", Location = new Point(20, 95), AutoSize = true });
            txtSearch.Location = new Point(130, 92); txtSearch.Width = 200; Controls.Add(txtSearch);

            Button btnSearch = new Button { Text = "Search", Location = new Point(345, 90), Width = 90, Height = 28 };
            btnSearch.Click += BtnSearch_Click;
            Controls.Add(btnSearch);

            Button btnShowAll = new Button { Text = "Show All", Location = new Point(445, 90), Width = 95, Height = 28 };
            btnShowAll.Click += (s, e) => RefreshGrid();
            Controls.Add(btnShowAll);

            dgvPatients.Location = new Point(20, 135);
            dgvPatients.Size = new Size(700, 290);
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.Columns.Add("Id", "ID");
            dgvPatients.Columns.Add("Name", "Name");
            dgvPatients.Columns.Add("Age", "Age");
            dgvPatients.Columns.Add("Phone", "Phone");
            Controls.Add(dgvPatients);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                !int.TryParse(txtId.Text, out int id) ||
                !int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Please ensure the name is not empty and ID and Age are valid numbers.");
                return;
            }

            if (DataStore.Patients.SearchById(id) != null)
            {
                MessageBox.Show("Patient ID already exists!");
                return;
            }

            Patient p = new Patient(id, txtName.Text.Trim(), age, txtPhone.Text.Trim());
            DataStore.Patients.Add(p);
            DataStore.UndoStack.Push(new ClinicAction("Add", p));
            DataStore.LastActionText = $"Last Action: Added patient ({p.Name})";

            txtId.Clear(); txtName.Clear(); txtAge.Clear(); txtPhone.Clear();
            RefreshGrid();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Please enter a valid ID in the Patient ID field to delete.");
                return;
            }

            Patient? deleted = DataStore.Patients.Delete(id);
            if (deleted == null)
            {
                MessageBox.Show("No patient found with this ID.");
                return;
            }

            DataStore.UndoStack.Push(new ClinicAction("Delete", deleted));
            DataStore.LastActionText = $"Last Action: Deleted patient ({deleted.Name})";
            txtId.Clear();
            RefreshGrid();
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            Patient? found = DataStore.Patients.SearchByName(txtSearch.Text.Trim());
            if (found == null)
            {
                MessageBox.Show("Patient not found.");
                return;
            }

            dgvPatients.Rows.Clear();
            dgvPatients.Rows.Add(found.Id, found.Name, found.Age, found.Phone);
        }

        private void RefreshGrid()
        {
            dgvPatients.Rows.Clear();
            PatientNode? current = DataStore.Patients.Head;
            while (current != null)
            {
                dgvPatients.Rows.Add(current.Data.Id, current.Data.Name, current.Data.Age, current.Data.Phone);
                current = current.Next;
            }
        }
    }
}