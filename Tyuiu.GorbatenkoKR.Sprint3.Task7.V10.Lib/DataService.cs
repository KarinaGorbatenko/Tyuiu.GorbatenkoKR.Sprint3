using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task7.V10.Lib
{
    public class DataService : ISprint3Task7V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Sin(x) + 3 == 0)
                {
                    result[index] = 0;
                }
                else
                {
                    double f = ((5 * x + 2.5) / (Math.Sin(x) + 3)) + 2 * x + Math.Cos(x);
                    result[index] = Math.Round(f, 2);
                }
                index++;
            }

            return result;
        }
    }
}
