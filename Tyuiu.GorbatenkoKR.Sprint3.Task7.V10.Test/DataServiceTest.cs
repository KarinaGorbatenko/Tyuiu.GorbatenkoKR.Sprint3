using Tyuiu.GorbatenkoKR.Sprint3.Task7.V10.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task7.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            Assert.AreEqual(11, res.Length);
            Assert.AreEqual(-15.4, res[0]);
        }
    }
}
