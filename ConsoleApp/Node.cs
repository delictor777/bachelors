using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp
{
    public class Node
    {
        public Node? left;
        public Node? right;
        public List<int> Point;
        public int DuplicateCount;
        public Node(List<int> points)
        {
            Point = points;
            DuplicateCount = 0;
        }

        public Node()
        {
            Point = new List<int>();
            DuplicateCount = 0;
        }
    }
}
