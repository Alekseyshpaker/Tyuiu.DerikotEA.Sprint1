using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.DerikotEA.Sprint1.Task4.V5.Lib
{
    public class DataService : ISprint1Task4V5
    {
        public double Calculate(double x, double y)
        {
            var res = 1.0 / Math.Abs(x + Math.Sqrt(y));
            return Math.Round(res, 3);
        }
    }
}
