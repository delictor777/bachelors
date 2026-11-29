namespace ConsoleApp;

class Program
{
    static void Main()
    {
        List<List<int>> points = new List<List<int>>
    {
    new() { 12, 45, 78 },
    new() {13, 23, 32 },
    new() {13, 23, 32},
    new(){ 13, 23, 14}
};

        KDTree tree = new KDTree(points, 3);
        tree.PrintTree();

        List<List<int>> traversal = tree.LevelBreadthTraversal();

        for (int i = 0; i < traversal.Count; i++)
        {
            string result = "[ ";
            for(int j = 0; j < traversal[i].Count; j++)
            {
                result += traversal[i][j].ToString() + "; ";
            }

            result += "] ";

            Console.Write(result);
        }
    }


}