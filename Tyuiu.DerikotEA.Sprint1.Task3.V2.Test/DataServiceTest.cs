using Tyuiu.DerikotEA.Sprint1.Task3.V2.Lib;

namespace Tyuiu.DerikotEA.Sprint1.Task3.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double priceNotebook = 2.75;
            int amountNotebook = 5;
            double pricePencil = 0.85;
            int amountPencil = 2;
            var res = ds.PurchaseAmount(priceNotebook, amountNotebook, pricePencil, amountPencil);
            Assert.AreEqual(15.45, res);
        }
    }
}
