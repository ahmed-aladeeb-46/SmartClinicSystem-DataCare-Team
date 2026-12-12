using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinicSystem
{
    public partial class Form1 : Form
    {
        private Label lblLastAction = new Label();

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            FileManager.Load();
            FormClosing += (s, e) => FileManager.Save();
        }

        private void SetupUI()
        {
            Text = "Smart Clinic Management System - DataCare Team";
            Size = new Size(540, 420);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Smart Clinic Management System",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(95, 20),
                AutoSize = true
            };
            Controls.Add(lblTitle);

            Button btnPatients = new Button { Text = "1. Patients Record (Linked List)", Location = new Point(110, 75), Size = new Size(300, 42) };
            btnPatients.Click += (s, e) =>
            {
                new PatientsForm().ShowDialog();
                lblLastAction.Text = DataStore.LastActionText;
            };
            Controls.Add(btnPatients);

            Button btnQueue = new Button { Text = "2. Waiting Queue (Queue)", Location = new Point(110, 127), Size = new Size(300, 42) };
            btnQueue.Click += (s, e) => new WaitingForm().ShowDialog();
            Controls.Add(btnQueue);

            Button btnDoctors = new Button { Text = "3. Doctors Directory (Binary Search Tree)", Location = new Point(110, 179), Size = new Size(300, 42) };
            btnDoctors.Click += (s, e) => new DoctorsForm().ShowDialog();
            Controls.Add(btnDoctors);

            Button btnUndo = new Button { Text = "4. Undo Last Action (Stack)", Location = new Point(110, 231), Size = new Size(300, 42) };
            btnUndo.Click += BtnUndo_Click;
            Controls.Add(btnUndo);

            Button btnSave = new Button { Text = "5. Save Data to File (Save)", Location = new Point(110, 283), Size = new Size(300, 38) };
            btnSave.Click += (s, e) =>
            {
                FileManager.Save();
                MessageBox.Show("Data saved successfully to clinic_data.txt");
            };
            Controls.Add(btnSave);

            lblLastAction.Text = DataStore.LastActionText;
            lblLastAction.ForeColor = Color.DarkBlue;
            lblLastAction.Location = new Point(110, 335);
            lblLastAction.AutoSize = true;
            Controls.Add(lblLastAction);
        }

        private void BtnUndo_Click(object? sender, EventArgs e)
        {
            if (DataStore.UndoStack.IsEmpty())
            {
                MessageBox.Show("No actions available to undo!");
                return;
            }

            ClinicAction? last = DataStore.UndoStack.Pop();
            if (last!.ActionType == "Add")
            {
                DataStore.Patients.Delete(last.PatientData.Id);
                DataStore.LastActionText = $"Undone: Removed patient ({last.PatientData.Name})";
            }
            else if (last.ActionType == "Delete")
            {
                DataStore.Patients.Add(last.PatientData);
                DataStore.LastActionText = $"Undone: Restored patient ({last.PatientData.Name})";
            }

            lblLastAction.Text = DataStore.LastActionText;
            MessageBox.Show(DataStore.LastActionText);
        }
    }
}