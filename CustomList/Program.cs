namespace CustomList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomList<int> list = new CustomList<int>();
            list.Add(1);
            list.AddRange([2, 3, 4]);
            list.Remove(1);
        }
    }
}
