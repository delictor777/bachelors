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
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        tree.AddPoint(new () { 13, 23, 32 });
        tree.PrintTree();

        Console.WriteLine(tree.FindPoint(new() { 13, 23, 32 }));
    }


}