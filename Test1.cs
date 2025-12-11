namespace Test4
{
    [TestClass]
    public sealed class Test4
{
    [TestMethod]
    public void TestMethod1()
    {
    }


    public class MyIntegerList
    {
        private List<int> list = new List<int>();

        public void Add(params int[] numbers) => list.AddRange(numbers);
        public List<int> GetList() => new List<int>(list);
        public double Average() => list.Count > 0 ? list.Average() : 0;

        public void RemoveFarFromAverage(double limit)
        {
            if (list.Count == 0) return;
            double avg = list.Average();
            list.RemoveAll(x => Math.Abs(x - avg) > limit);
        }

        public void SortDescending() => list.Sort((a, b) => b.CompareTo(a));
    }


    [TestMethod]
    public void Test1_RemoveFarFromAverage()
    {
        MyIntegerList list = new MyIntegerList();
        list.Add(10, 20, 30, 40);

        list.RemoveFarFromAverage(5);

        var result = list.GetList();
        CollectionAssert.AreEqual(new List<int> { 20, 30 }, result);
    }


    [TestMethod]
    public void Test2_SortDescending()
    {
        MyIntegerList list = new MyIntegerList();
        list.Add(5, 1, 8, 3);

        list.SortDescending();

        var result = list.GetList();
        CollectionAssert.AreEqual(new List<int> { 8, 5, 3, 1 }, result);
    }


    [TestMethod]
    public void Test3_RemoveThenSort()
    {
        MyIntegerList list = new MyIntegerList();
        list.Add(100, 50, 80, 30, 60);
        list.RemoveFarFromAverage(20);
        list.SortDescending();

        var result = list.GetList();
        CollectionAssert.AreEqual(new List<int> { 80, 60, 50 }, result);
    }


    [TestMethod]
    public void Test4_SingleElement()
    {
        MyIntegerList list = new MyIntegerList();
        list.Add(7);

        list.RemoveFarFromAverage(0.5);
        list.SortDescending();

        var result = list.GetList();
        CollectionAssert.AreEqual(new List<int> { 7 }, result);
    }


    [TestMethod]
    public void Test5_AllSameElements()
    {
        MyIntegerList list = new MyIntegerList();
        list.Add(5, 5, 5, 5);

        list.RemoveFarFromAverage(0);
        list.SortDescending();

        var result = list.GetList();
        Assert.AreEqual(4, result.Count);
        Assert.IsTrue(result.All(x => x == 5));
    }
}
}