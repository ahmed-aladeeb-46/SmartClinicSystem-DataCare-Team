namespace SmartClinicSystem
{
    public static class DataStore
    {
        public static PatientList Patients { get; } = new PatientList();
        public static ClinicQueue WaitingQueue { get; } = new ClinicQueue();
        public static ActionStack UndoStack { get; } = new ActionStack();
        public static DoctorBST Doctors { get; } = new DoctorBST();
        public static string LastActionText { get; set; } = "No Actions Records Yet";
    }
}