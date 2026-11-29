namespace ConsoleApp
{
    public class KDTree
    {
        private int k;
        private Node? Root;
        public KDTree(List<List<int>> points, int k)
        { 
            if (k <= 0)
                throw new ArgumentOutOfRangeException("k must be greater than 0.");

            ArgumentNullException.ThrowIfNull(points);
            
            for(int i = 0; i < points.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(points[i]);

                if (points[i].Count != k)
                    throw new ArgumentOutOfRangeException(nameof(k), "must be equal to k");
            }

            this.k = k;
            Root = BuildTree(points, 0);
        }

        public KDTree(int k)
        {
            if (k <= 0)
                throw new ArgumentOutOfRangeException("k must be greater than 0.");

            this.k = k;
            Root = null;
        }

        private Node? BuildTree(List<List<int>> p, int depth)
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

                int cmp = ComparePoints(currentPoints, median, axis);

                if (cmp < 0)
                    leftSubtree.Add(currentPoints);

                else if (cmp > 0)
                    rightSubtree.Add(currentPoints);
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

        public int FindPoint(List<int> point)
        {
            if (point == null)
                return 0;
            if (point.Count == 0 || point.Count != k)
                return 0;

            Node? node = _findNode(point, Root, 0);

            if (node == null)
                return 0;

            return node.DuplicateCount + 1;
        }

        private Node? _findNode(List<int> point, Node? node, int depth)
        {
            if (node == null)
                return null;

            int axis = depth % k;

            int cmp = ComparePoints(point, node.Point, axis);

            if (cmp == 0)
                return node;

            else if (cmp < 0)
                return _findNode(point, node.left, depth + 1);

            else
                return _findNode(point, node.right, depth + 1);
        }

        public void AddPoint(List<int> point)
        {
            if (point == null || point.Count != k)
                return;

            Root = _addPoint(point, Root, 0);
        }

        private Node _addPoint(List<int> point, Node? node, int depth)
        {
            if (node == null)
            {
                Node newNode = new Node();

                for (int i = 0; i < k; i++)
                {
                    newNode.Point.Add(point[i]);
                }

                return newNode;
            }

            else
            {
                int axis = depth % k;
                int cmp = ComparePoints(point, node.Point, axis);

                if (cmp == 0)
                {
                    node.DuplicateCount++;
                    return node;
                }

                else if (cmp < 0)
                {
                    node.left = _addPoint(point, node.left, depth + 1);
                    return node;
                }

                else
                {
                    node.right = _addPoint(point, node.right, depth + 1);
                    return node;
                }
            }
        }

        public List<List<int>> RangeSearch(List<int> min, List<int> max, bool withDuplicates = true)
        {
            List<List<int>> result = new List<List<int>>();

            if (Root == null)
                return result;

            if (min == null || min.Count != k)
                return result;

            if (max == null || max.Count != k)
                return result;

            for (int i = 0; i < k; i++)
            {
                if (min[i] > max[i])
                    return result;
            }


            _rangeSearch(result, min, max, Root, 0, withDuplicates);

            return result;
        }

        private void _rangeSearch(List<List<int>> result, List<int> min, List<int> max, Node? node, int depth, bool withDuplicates)
        {
            if (node == null)
                return;

            bool inRange = true;

            for (int i = 0; i < k; i++)
            {
                if (node.Point[i] < min[i] || node.Point[i] > max[i])
                {
                    inRange = false;
                    break;
                }
            }

            if (inRange == true)
            {
                List<int> point = new List<int>();

                for (int i = 0; i < k; i++)
                {
                    point.Add(node.Point[i]);
                }


                if (withDuplicates == true)
                    for (int i = 0; i < node.DuplicateCount; i++)
                        result.Add(point);

                result.Add(point);
            }

            int axis = depth % k;
            int range = node.Point[axis];

            if (min[axis] <= range)
                _rangeSearch(result, min, max, node.left, depth + 1, withDuplicates);

            if (max[axis] >= range)
                _rangeSearch(result, min, max, node.right, depth + 1, withDuplicates);
        }

        public List<int> GetNearestPoint(List<int> point)
        {
            List<int> result = new List<int>();

            if (Root == null)
                return result;

            if (point == null || point.Count != k)
                return result;

            long bestDistance = Int64.MaxValue;

            Node? nearestNode = null;
            _getNearestNode(point, Root, ref nearestNode, ref bestDistance, 0);

            if (nearestNode == null)
                return result;

            for (int i = 0; i < k; i++)
                result.Add(nearestNode.Point[i]);

            return result;
        }

        private void _getNearestNode(List<int>targetPoint, Node? node, ref Node? bestNode, ref long bestDistance, int depth)
        {
            if (node == null)
                return;

            long quadraticSum = 0;

            for(int i = 0; i < k; i++)
            {
                long diff = (long)targetPoint[i] - node.Point[i];
                quadraticSum += diff * diff;
            }

            if (quadraticSum == 0)
            {
                bestNode = node;
                bestDistance = 0;
                return;
            }

            if (quadraticSum < bestDistance)
            {
                bestDistance = quadraticSum;
                bestNode = node;
            }

            int axis = depth % k;

            int cmp = ComparePoints(targetPoint, node.Point, axis);

            if (cmp < 0)
            {
                _getNearestNode(targetPoint, node.left, ref bestNode, ref bestDistance, depth + 1);

                long dist = (long)targetPoint[axis] - node.Point[axis];
                dist *= dist;

                if (dist < bestDistance)
                    _getNearestNode(targetPoint, node.right, ref bestNode, ref bestDistance, depth + 1);
            }

            else
            {
                _getNearestNode(targetPoint, node.right, ref bestNode, ref bestDistance, depth + 1);

                long dist = (long)targetPoint[axis] - node.Point[axis];
                dist *= dist;

                if (dist < bestDistance)
                    _getNearestNode(targetPoint, node.left, ref bestNode, ref bestDistance, depth + 1);
            }
        }

        public void RebuildTree()
        {
            if (Root == null)
                return;

            List<List<int>> allPoints = new List<List<int>>();
            _preorderDepthTraversal(allPoints, Root, true);

            Root = BuildTree(allPoints, 0);
        }

        public int GetPointCount(bool withDuplicates = true)
        {
            return _getNodeCount(Root, withDuplicates);
        }

        private int _getNodeCount(Node? node, bool withDuplicates)
        {
            int count = 0;

            if (node == null)
                return 0;

            if(withDuplicates == true)
                count += node.DuplicateCount;
            
            count ++;

            return count + _getNodeCount(node.left, withDuplicates) + _getNodeCount(node.right, withDuplicates);
        }

        public void ClearTree()
        {
            Root = null;
        }

        public void DeletePoint(List<int>point)
        {
            if (Root == null)
                return;

            if (point == null || point.Count != k)
                return;

            Root = _deleteNode(point, Root, 0);
        }

        private Node? _deleteNode(List<int> point, Node? node, int depth)
        {
            if (node == null)
                return null;

            int axis = depth % k;
            int cmp = ComparePoints(point, node.Point, axis);

            if (cmp < 0)
            {
                node.left = _deleteNode(point, node.left, depth + 1);
                return node;
            }

            else if (cmp > 0)
            {
                node.right = _deleteNode(point, node.right, depth + 1);
                return node;
            }

            else
            {
                if(node.DuplicateCount > 0)
                {
                    node.DuplicateCount--;
                    return node;
                }

                else
                {
                    if (node.left == null && node.right == null)
                        return null;

                    if(node.right != null)
                    {
                        Node? minNodeOnAxis = _getMinOnAxis(node.right, depth + 1, axis);
                        List<int> p = new List<int>();
                        
                        if (minNodeOnAxis == null)
                            return null;

                        for(int i = 0; i < k; i++)
                        {
                            p.Add(minNodeOnAxis.Point[i]);
                        }

                        node.Point = p;
                        node.DuplicateCount = minNodeOnAxis.DuplicateCount;
                        minNodeOnAxis.DuplicateCount = 0;
                        node.right = _deleteNode(p, node.right, depth + 1);

                        return node;
                    }

                    else if(node.left != null)
                    {
                        Node? maxNodeOnAxis = _getMaxOnAxis(node.left, depth + 1, axis);
                        List<int> p = new List<int>();

                        if (maxNodeOnAxis == null)
                            return null;

                        for(int i = 0; i < k; i++)
                        {
                            p.Add(maxNodeOnAxis.Point[i]);
                        }

                        node.Point = p;
                        node.DuplicateCount = maxNodeOnAxis.DuplicateCount;
                        maxNodeOnAxis.DuplicateCount = 0;
                        node.left = _deleteNode(p, node.left, depth + 1);

                        return node;
                    }

                }
            }
            return null;
        }
    }
}
