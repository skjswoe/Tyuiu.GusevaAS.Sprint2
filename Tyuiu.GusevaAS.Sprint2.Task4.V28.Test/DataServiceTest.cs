using Tyuiu.GusevaAS.Sprint2.Task4.V28.Lib;

namespace Tyuiu.GusevaAS.Sprint2.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double x = 1;
            double y = 10;
            double wait = 21.0;

            double res = ds.Calculate(x, y);
            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();

            double x = 10;
            double y = 5;
            double wait = -4.167;

            double res = ds.Calculate(x, y);
            Assert.AreEqual(wait, res);
        }
    }
}
