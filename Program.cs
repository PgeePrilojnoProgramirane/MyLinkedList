using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
           MyLinkedList l1= new MyLinkedList();
           
            l1.AddLast(4);
            l1.AddLast(20);
            l1.AddLast(19);
            l1.AddLast(22);
            Console.WriteLine("........................");
            l1.Print();
            Console.WriteLine("........................");
            Console.WriteLine(l1[3]);
            Console.WriteLine("........................");
            l1.Reverse();
            l1.Print();
        }
    }
}
