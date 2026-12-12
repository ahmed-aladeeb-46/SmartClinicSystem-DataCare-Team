namespace SmartClinicSystem
{
    public class StackNode
    {
        public ClinicAction Data { get; set; }
        public StackNode? Next { get; set; }

        public StackNode(ClinicAction data)
        {
            Data = data;
            Next = null;
        }
    }

    public class ActionStack
    {
        public StackNode? Top { get; private set; }

        public bool IsEmpty()
        {
            return Top == null;
        }

        public void Push(ClinicAction action)
        {
            StackNode newNode = new StackNode(action);
            newNode.Next = Top;
            Top = newNode;
        }

        public ClinicAction? Pop()
        {
            if (Top == null) return null;

            ClinicAction action = Top.Data;
            Top = Top.Next;
            return action;
        }

        public ClinicAction? Peek()
        {
            return Top?.Data;
        }
    }
}