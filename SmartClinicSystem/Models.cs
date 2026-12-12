using System;

namespace SmartClinicSystem
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }

        public Patient(int id, string name, int age, string phone)
        {
            Id = id;
            Name = name;
            Age = age;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}";
        }
    }

    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; }

        public Doctor(int id, string name, string specialty)
        {
            Id = id;
            Name = name;
            Specialty = specialty;
        }
    }

    public class ClinicAction
    {
        public string ActionType { get; set; }
        public Patient PatientData { get; set; }

        public ClinicAction(string actionType, Patient patientData)
        {
            ActionType = actionType;
            PatientData = patientData;
        }
    }
}