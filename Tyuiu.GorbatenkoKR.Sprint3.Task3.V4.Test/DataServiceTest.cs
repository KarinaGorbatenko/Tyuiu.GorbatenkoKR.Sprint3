using Tyuiu.GorbatenkoKR.Sprint3.Task3.V4.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task3.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidDeleteCharInString()
        {
            DataService ds = new DataService();

            string str = "plkjjdw cvjkl";
            char item = 'j';
            string wait = "plkdw cvkl";

            string res = ds.DeleteCharInString(str, item);

            Assert.AreEqual(wait, res);
        }
    }
}
