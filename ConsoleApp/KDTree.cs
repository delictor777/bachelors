using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace ConsoleApp
{
    public class KDTree
    {
        private List<List<int>> Points = new List<List<int>>();

        private int k;
        private Node? Root;
        public KDTree(List<List<int>> points, int k)
        {
            Points = points;
            this.k = k;
            Root = BuildTree(Points, 0);
        }

        public Node? BuildTree(List<List<int>> p, int depth)
        {
            if (p == null)
                return null;
            if (p.Count == 0)
                return null;

            int axis = depth % k;

            List<List<int>> uniquePoints = GetUniquePoints(p);

            int medianIndex = GetMedianIndex(uniquePoints, axis);
            List<int> median = uniquePoints[medianIndex];

            Node node = new Node(median);

            List<List<int>> leftSubtree = new List<List<int>>();
            List<List<int>> rightSubtree = new List<List<int>>();

            bool isMedian = true;

            for (int i = 0; i < p.Count; i++)
            {
                if (p[i].SequenceEqual(median))
                {
                    if (!isMedian)
                        node.DuplicateCount++;

                    isMedian = false;

                    continue;
                }

                List<int> currentPoints = p[i];


                if (currentPoints[axis] < median[axis])
                    leftSubtree.Add(currentPoints);

                else if (currentPoints[axis] > median[axis])
                    rightSubtree.Add(currentPoints);

                else
                {
                    for (int j = 1; j < k; j++)
                    {
                        int nextAxis = (depth + j) % k;

                        if (currentPoints[nextAxis] < median[nextAxis])
                        {
                            leftSubtree.Add(currentPoints);
                            break;
                        }

                        if (currentPoints[nextAxis] > median[nextAxis])
                        {
                            rightSubtree.Add(currentPoints);
                            break;
                        }
                    }
                }
            }

            depth++;

            node.left = BuildTree(leftSubtree, depth);
            node.right = BuildTree(rightSubtree, depth);

            return node;
        }

        private int GetMedianIndex(List<List<int>> uniquePoints, int axis)
        {

            uniquePoints.Sort((p1, p2) => ComparePoints(p1, p2, axis));

            return uniquePoints.Count / 2;
        }

        private int ComparePoints(List<int> p1, List<int> p2, int axis)
        {
            for (int i = 0; i < k; i++)
            {
                int currentAxis = (axis + i) % k;

                int comparison = p1[currentAxis].CompareTo(p2[currentAxis]);

                if (comparison != 0)
                    return comparison;
            }

            return 0;
        }


        private List<List<int>> GetUniquePoints(List<List<int>> points)
        {
            List<List<int>> uniquePoints = new List<List<int>>();

            for (int i = 0; i < points.Count; i++)
            {
                bool duplicate = false;

                foreach (var point in uniquePoints)
                {
                    if (points[i].SequenceEqual(point))
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (duplicate == false)
                    uniquePoints.Add(points[i]);
            }



            return uniquePoints;
        }


        public void PrintTree()
        {
            if (Root == null)
            {
                Console.WriteLine("Tree is empty!");
                return;
            }

            Print(Root, "", 0, false, true);
        }

        private void Print(Node? node, string prefix, int depth, bool isLeft, bool isRoot)
        {
            if (node == null)
                return;

            string rightPrefix = prefix;
            string leftPrefix = prefix;


            if (!isRoot && !isLeft)
            {
                leftPrefix += "|   ";
                rightPrefix += "    ";
            }

            else if (!isRoot && isLeft)
            {
                leftPrefix += "    ";
                rightPrefix += "|   ";
            }

            Print(node.right, rightPrefix, depth + 1, false, false);


            Console.Write(prefix);
            if (!isRoot && !isLeft)
            {
                Console.Write("/----");
            }

            else if (!isRoot && isLeft)
            {
                Console.Write("\\----");
            }

            Console.Write("(");
            for (int i = 0; i < node.Point.Count; i++)
            {
                Console.Write(node.Point[i] + "; ");
            }
            Console.Write(")");

            if (node.DuplicateCount != 0)
            {
                Console.Write(" x" + (node.DuplicateCount + 1));
            }

            Console.WriteLine();

            Print(node.left, leftPrefix, depth + 1, true, false);

        }

        public List<List<int>> PreorderDepthTraversal(bool withDuplicates = true)
        {
            List<List<int>> result = new List<List<int>>();

            _preorderDepthTraversal(result, Root, withDuplicates);

            return result;
        }

        private void _preorderDepthTraversal(List<List<int>> result, Node? node, bool withDuplicates)
        {
            if (node == null)
                return;

            List<int> coordinates = new List<int>();
            for (int i = 0; i < node.Point.Count; i++)
            {
                coordinates.Add(node.Point[i]);
            }

            if (withDuplicates)
            {
                for (int i = 0; i < node.DuplicateCount + 1; i++)
                {
                    result.Add(coordinates);
                }
            }

            else
            {
                result.Add(coordinates);
            }


            _preorderDepthTraversal(result, node.left, withDuplicates);
            _preorderDepthTraversal(result, node.right, withDuplicates);
        }

        public List<List<int>> LevelBreadthTraversal(bool withDuplicates = true)
        {
            List<List<int>> result = new List<List<int>>();

            _levelBreadthTraversal(result, withDuplicates);

            return result;
        }

        private void _levelBreadthTraversal(List<List<int>> result, bool withDuplicates)
        {
            if (Root == null)
                return;

            Queue<Node> queue = new Queue<Node>();

            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                Node node = queue.Dequeue();
                List<int> coordinates = new List<int>();

                for (int i = 0; i < node.Point.Count; i++)
                {
                    coordinates.Add(node.Point[i]);
                }

                if (withDuplicates)
                {
                    for (int i = 0; i < node.DuplicateCount + 1; i++)
                    {
                        result.Add(coordinates);
                    }
                }

                else
                {
                    result.Add(coordinates);
                }

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

        }

        public List<int>? GetMinOnAxis(int axis)
        {
            if (Root == null)
                return null;

            if (axis < 0 || axis > k - 1)
                return null;


            Node? resultNode = _getMinOnAxis(Root, 0, axis);

            if (resultNode == null || resultNode.Point.Count == 0)
                return null;
            else
            {
                List<int> result = new List<int>();
                for (int i = 0; i < resultNode.Point.Count; i++)
                    result.Add(resultNode.Point[i]);

                return result;
            }
        }

        private Node? _getMinOnAxis(Node? node, int depth, int axis)
        {
            if (node == null)
                return null;

            int currentAxis = depth % k;

            if (currentAxis == axis)
            {
                Node? next = _getMinOnAxis(node.left, depth + 1, axis);

                if (next == null)
                    return node;

                else
                {
                    if (ComparePoints(node.Point, next.Point, axis) > 0)
                        return next;

                    else
                        return node;
                }
            }

            else
            {
                Node? nextLeft = _getMinOnAxis(node.left, depth + 1, axis);
                Node? nextRight = _getMinOnAxis(node.right, depth + 1, axis);

                if (nextLeft != null && nextRight != null)
                {
                    if (ComparePoints(nextLeft.Point, nextRight.Point, axis) < 0)
                        if (ComparePoints(nextLeft.Point, node.Point, axis) < 0)
                            return nextLeft;
                        else return node;

                    else
                        if (ComparePoints(nextRight.Point, node.Point, axis) < 0)
                            return nextRight;
                        else return node;
                }

                if (nextLeft == null)
                {
                    if (nextRight == null)
                        return node;
                    else
                        if (ComparePoints(nextRight.Point, node.Point, axis) < 0)
                            return nextRight;
                        else return node;
                }

                else if (nextRight == null)
                {
                    if (ComparePoints(nextLeft.Point, node.Point, axis) < 0)
                        return nextLeft;
                    return node;
                }

            }

            return null;
        }

        public List<int>? GetMaxOnAxis(int axis)
        {
            if (Root == null)
                return null;

            if (axis < 0 || axis > k - 1)
                return null;


            Node? resultNode = _getMaxOnAxis(Root, 0, axis);

            if (resultNode == null || resultNode.Point.Count == 0)
                return null;
            else
            {
                List<int> result = new List<int>();
                for (int i = 0; i < resultNode.Point.Count; i++)
                    result.Add(resultNode.Point[i]);

                return result;
            }
        }

        private Node? _getMaxOnAxis(Node? node, int depth, int axis)
        {
            if (node == null)
                return null;

            int currentAxis = depth % k;

            if (currentAxis == axis)
            {
                Node? next = _getMaxOnAxis(node.right, depth + 1, axis);

                if (next == null)
                    return node;

                else
                {
                    if (ComparePoints(node.Point, next.Point, axis) < 0)
                        return next;

                    else
                        return node;
                }
            }

            else
            {
                Node? nextLeft = _getMaxOnAxis(node.left, depth + 1, axis);
                Node? nextRight = _getMaxOnAxis(node.right, depth + 1, axis);

                if (nextLeft != null && nextRight != null)
                {
                    if (ComparePoints(nextLeft.Point, nextRight.Point, axis) > 0)
                        if (ComparePoints(nextLeft.Point, node.Point, axis) > 0)
                            return nextLeft;
                        else return node;

                    else
                        if (ComparePoints(nextRight.Point, node.Point, axis) > 0)
                            return nextRight;
                        else return node;
                }

                if (nextLeft == null)
                {
                    if (nextRight == null)
                        return node;
                    else
                        if (ComparePoints(nextRight.Point, node.Point, axis) > 0)
                            return nextRight;
                        else return node;
                }

                else if (nextRight == null)
                {
                    if (ComparePoints(nextLeft.Point, node.Point, axis) > 0)
                        return nextLeft;
                    return node;
                }

            }

            return null;
        }
    }
}
