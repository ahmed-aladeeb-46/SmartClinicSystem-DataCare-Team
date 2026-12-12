using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinicSystem
{
    public partial class WaitingForm : Form
    {
        private ComboBox cmbPatients = new ComboBox();
        private ListBox lstQueue = new ListBox();
        private Label lblCurrent = new Label();

        public WaitingForm()
        {
            InitializeComponent();
            SetupUI();
            LoadPatients();
            RefreshQueue();
        }

        private void SetupUI()
        {
            Text = "Waiting Queue (Queue - FIFO)";
            Size = new Size(530, 420);
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label { Text = "Select Patient:", Location = new Point(30, 25), AutoSize = true });
            cmbPatients.Location = new Point(130, 22);
            cmbPatients.Width = 200;
            cmbPatients.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbPatients);

            Button btnBook = new Button { Text = "Book Turn (Enqueue)", Location = new Point(345, 20), Width = 145, Height = 30 };
            btnBook.Click += BtnBook_Click;
            Controls.Add(btnBook);

            Button btnCallNext = new Button { Text = "Call Next (Dequeue)", Location = new Point(30, 65), Width = 155, Height = 35 };
            btnCallNext.Click += BtnCallNext_Click;
            Controls.Add(btnCallNext);

            lblCurrent.Text = "Current Patient: None";
            lblCurrent.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblCurrent.ForeColor = Color.DarkGreen;
            lblCurrent.Location = new Point(200, 72);
            lblCurrent.AutoSize = true;
            Controls.Add(lblCurrent);

            lstQueue.Location = new Point(30, 120);
            lstQueue.Size = new Size(460, 230);
            Controls.Add(lstQueue);
        }

        private void LoadPatients()
        {
            cmbPatients.Items.Clear();
            PatientNode? current = DataStore.Patients.Head;
            while (current != null)
            {
                cmbPatients.Items.Add(current.Data);
                current = current.Next;
            }
            if (cmbPatients.Items.Count > 0) cmbPatients.SelectedIndex = 0;
        }

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (cmbPatients.SelectedItem is not Patient selected)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DataStore.WaitingQueue.Enqueue(selected);
            RefreshQueue();
        }

        private void BtnCallNext_Click(object? sender, EventArgs e)
        {
            if (DataStore.WaitingQueue.IsEmpty())
            {
                MessageBox.Show("The waiting queue is currently empty!");
                lblCurrent.Text = "Current Patient: None";
                return;
            }

            Patient? next = DataStore.WaitingQueue.Dequeue();
            lblCurrent.Text = $"Current Patient: {next!.Name} (ID: {next.Id})";
            RefreshQueue();
        }

        private void RefreshQueue()
        {
            lstQueue.Items.Clear();
            QueueNode? current = DataStore.WaitingQueue.Front;
            int order = 1;
            while (current != null)
            {
                lstQueue.Items.Add($"{order}. {current.Data.Name} (ID: {current.Data.Id})");
                current = current.Next;
                order++;
            }
        }
    }
}