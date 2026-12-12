using System.IO;

namespace SmartClinicSystem
{
    public static class FileManager
    {
        private static readonly string FilePath = "clinic_data.txt";

        public static void Save()
        {
            using StreamWriter writer = new StreamWriter(FilePath);

            PatientNode? pNode = DataStore.Patients.Head;
            while (pNode != null)
            {
                Patient p = pNode.Data;
                writer.WriteLine($"PATIENT|{p.Id}|{p.Name}|{p.Age}|{p.Phone}");
                pNode = pNode.Next;
            }

            DataStore.Doctors.InOrder(d =>
            {
                writer.WriteLine($"DOCTOR|{d.Id}|{d.Name}|{d.Specialty}");
            });
        }

        public static void Load()
        {
            if (!File.Exists(FilePath)) return;

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 5 && parts[0] == "PATIENT")
                {
                    if (int.TryParse(parts[1], out int id) && int.TryParse(parts[3], out int age))
                    {
                        DataStore.Patients.Add(new Patient(id, parts[2], age, parts[4]));
                    }
                }
                else if (parts.Length == 4 && parts[0] == "DOCTOR")
                {
                    if (int.TryParse(parts[1], out int id))
                    {
                        DataStore.Doctors.Insert(new Doctor(id, parts[2], parts[3]));
                    }
                }
            }
        }
    }
}