using Tyuiu.GorbatenkoKR.Sprint3.Task0.V17.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task0.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService service = new DataService();

            double expected = -0.708723873227953;
            double actual = service.GetSumSeries(1, 10);

            Assert.AreEqual(expected, actual, 0.000001);
        }

        [TestMethod]
        public void ValidGetSumSeriesOneValue()
        {
            DataService service = new DataService();

            double expected = System.Math.Cos(1) * 0.5;
            double actual = service.GetSumSeries(1, 1);

            Assert.AreEqual(expected, actual, 0.000001);
        }
    }
}