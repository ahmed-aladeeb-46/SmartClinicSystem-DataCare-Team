using System;

namespace SmartClinicSystem
{
    public class PatientNode
    {
        public Patient Data { get; set; }
        public PatientNode? Next { get; set; }

        public PatientNode(Patient data)
        {
            Data = data;
            Next = null;
        }
    }

    public class PatientList
    {
        public PatientNode? Head { get; private set; }
        public PatientNode? Tail { get; private set; }

        public void Add(Patient p)
        {
            PatientNode newNode = new PatientNode(p);
            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                Tail!.Next = newNode;
                Tail = newNode;
            }
        }

        public Patient? Delete(int id)
        {
            if (Head == null) return null;

            if (Head.Data.Id == id)
            {
                Patient removed = Head.Data;
                Head = Head.Next;
                if (Head == null) Tail = null;
                return removed;
            }

            PatientNode current = Head;
            while (current.Next != null)
            {
                if (current.Next.Data.Id == id)
                {
                    Patient removed = current.Next.Data;
                    if (current.Next == Tail) Tail = current;
                    current.Next = current.Next.Next;
                    return removed;
                }
                current = current.Next;
            }
            return null;
        }

        public Patient? SearchByName(string name)
        {
            PatientNode? current = Head;
            while (current != null)
            {
                if (current.Data.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return current.Data;
                current = current.Next;
            }
            return null;
        }

        public Patient? SearchById(int id)
        {
            PatientNode? current = Head;
            while (current != null)
            {
                if (current.Data.Id == id)
                    return current.Data;
                current = current.Next;
            }
            return null;
        }
    }
}