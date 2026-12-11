using Tyuiu.GorbatenkoKR.Sprint3.Task1.V11.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task1.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService service = new DataService();

            double expected = 0.00475162714971491;
            double actual = service.GetMultiplySeries(0.75, 1, 14);

            Assert.AreEqual(expected, actual, 0.000001);
        }

        [TestMethod]
        public void ValidGetMultiplySeriesOneValue()
        {
            DataService service = new DataService();

            double expected = 1.25;
            double actual = service.GetMultiplySeries(0.75, 1, 1);

            Assert.AreEqual(expected, actual, 0.000001);
        }
    }

}

