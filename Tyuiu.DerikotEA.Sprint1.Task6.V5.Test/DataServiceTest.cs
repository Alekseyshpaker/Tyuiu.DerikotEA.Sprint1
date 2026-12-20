using Tyuiu.DerikotEA.Sprint1.Task6.V5.Lib;

namespace Tyuiu.DerikotEA.Sprint1.Task6.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string str = "казак пошел в шалаш";
            string res = ds.CheckSymmetricalWords(str);
            Assert.AreEqual("казак шалаш", res);
        }
    }
}
