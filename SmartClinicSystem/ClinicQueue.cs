namespace SmartClinicSystem
{
    public class QueueNode
    {
        public Patient Data { get; set; }
        public QueueNode? Next { get; set; }

        public QueueNode(Patient data)
        {
            Data = data;
            Next = null;
        }
    }

    public class ClinicQueue
    {
        public QueueNode? Front { get; private set; }
        public QueueNode? Rear { get; private set; }
        public int Count { get; private set; }

        public bool IsEmpty()
        {
            return Front == null;
        }

        public void Enqueue(Patient p)
        {
            QueueNode newNode = new QueueNode(p);
            if (Rear == null)
            {
                Front = Rear = newNode;
            }
            else
            {
                Rear.Next = newNode;
                Rear = newNode;
            }
            Count++;
        }

        public Patient? Dequeue()
        {
            if (Front == null) return null;

            Patient p = Front.Data;
            Front = Front.Next;
            if (Front == null) Rear = null;
            Count--;
            return p;
        }

        public Patient? Peek()
        {
            return Front?.Data;
        }
    }
}