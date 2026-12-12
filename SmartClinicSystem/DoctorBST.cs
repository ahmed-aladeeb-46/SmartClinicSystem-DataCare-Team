using System;

namespace SmartClinicSystem
{
    public class DoctorTreeNode
    {
        public Doctor Data { get; set; }
        public DoctorTreeNode? Left { get; set; }
        public DoctorTreeNode? Right { get; set; }

        public DoctorTreeNode(Doctor data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class DoctorBST
    {
        public DoctorTreeNode? Root { get; private set; }

        public void Insert(Doctor d)
        {
            Root = InsertRec(Root, d);
        }

        private DoctorTreeNode InsertRec(DoctorTreeNode? node, Doctor d)
        {
            if (node == null) return new DoctorTreeNode(d);

            if (d.Id < node.Data.Id)
                node.Left = InsertRec(node.Left, d);
            else
                node.Right = InsertRec(node.Right, d);

            return node;
        }

        public Doctor? Search(int id)
        {
            DoctorTreeNode? current = Root;
            while (current != null)
            {
                if (id == current.Data.Id) return current.Data;
                current = id < current.Data.Id ? current.Left : current.Right;
            }
            return null;
        }

        public void InOrder(Action<Doctor> visit)
        {
            InOrderRec(Root, visit);
        }

        private void InOrderRec(DoctorTreeNode? node, Action<Doctor> visit)
        {
            if (node == null) return;
            InOrderRec(node.Left, visit);
            visit(node.Data);
            InOrderRec(node.Right, visit);
        }
    }
}