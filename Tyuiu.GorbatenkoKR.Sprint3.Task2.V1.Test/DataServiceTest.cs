using Tyuiu.GorbatenkoKR.Sprint3.Task2.V1.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task2.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService service = new DataService();

            double expected = 0.353;
            double actual = service.GetSumSeries(1, 10);

            Assert.AreEqual(expected, actual, 0.000001);
        }

        [TestMethod]
        public void ValidGetSumSeriesOneValue()
        {
            DataService service = new DataService();

            double expected = 0.210;
            double actual = service.GetSumSeries(1, 1);

            Assert.AreEqual(expected, actual, 0.000001);
        }
    
    }
}
