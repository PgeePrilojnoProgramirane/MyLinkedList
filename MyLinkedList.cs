using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyLinkedList
{
    public class MyLinkedList
    {
       private class Node
        {
            public int item;
            public Node next;
            public Node(int item)
            {  
                this.item = item;
            }

        }
        Node first, last;
       private int size;
        public int Size {  get { return size; } }

        public MyLinkedList() { }
        public bool IsEmpty()
        {
            return first == null;
        }
        public void AddFirst(int item)
        {
            Node node1 = new Node(item);
            if (IsEmpty())
            {
                first = node1;
                last = node1;
            }
            else
            {
                node1.next = first;
                first = node1;
            }
            size++;
        }
       
        public void Print()
        {
            Node current= first;
            while (current != null)
            {
                Console.WriteLine(current.item);
                current= current.next;
            }

        }
        public void AddLast(int item)
        {
            Node node = new Node(item);
            if (IsEmpty())
            {
                last = first = node;
            }
            else
            {
                last.next = node;
                last = node;
            }
            size++;
        }
        public int IndexOf(int item)
        {
            Node current= first;
            int index = 0;
            while(current != null)
            {
                if (current.item == item) return index;
                else
                {
                    current = current.next;
                    index++;
                }
            }
            return -1;
        }
        public bool Contains(int item)
        {
            if (IndexOf(item) != -1) return true;
            return false;
        }
        public void RemoveFirst()
        {
            if (IsEmpty()) throw new InvalidOperationException();
            Node node = first;
            first = first.next;
            node.next = null;
            size--;
        }
        private Node GetPrevious(Node node)
        {
            Node current = first;
            while(current != null)
            {
                if(current.next== node) return current;
                current = current.next;
            }
            return null;
        }
        public void RemoveLast()
        {
            if (IsEmpty()) throw new InvalidOperationException();
            if (size == 1)
            {
                first = last = null;
            }
            else
            {
                last = GetPrevious(last);
                last.next = null;
            }
            size--;
        }
      
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= size) throw new IndexOutOfRangeException();
            if (size == 0) throw new InvalidOperationException();
            Node current = first;
            for (int i = 0; i < index-1; i++)
            {
                current = current.next;

            }
            current.next = current.next.next;
           
        }
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= size) throw new IndexOutOfRangeException();
                Node current= first;
                for(int i = 0; i < index; i++) current= current.next;
                return current.item;
            }
            set
            {
                if (index < 0 || index >= size) throw new IndexOutOfRangeException();
                Node current = first;
                for (int i = 0; i < index; i++) current = current.next;
                current.item=value;
            }
        }
        public void InsertAt(int index, int item)
        {
            if (index < 0 || index > size) throw new IndexOutOfRangeException();
            Node node = new Node(item);
            if (index == 0)
            {
                AddFirst(item);
                return;
            }
            if (index == size)
            {
                AddLast(item);
                return;
            }
            Node current = first;
            for (int i = 0; i < index - 1; i++)
            {
                current = current.next;
            }
            node.next = current.next;
            current.next = node;
            size++;
        }
        public void Reverse()
        {
            if (IsEmpty()) throw new InvalidOperationException();
            MyLinkedList l=new MyLinkedList();
            Node current = first;
            while (current != null)
            {
                l.AddFirst(current.item);
                current = current.next;
            }
            first = l.first;
            last = l.last;

        }
    }
}
