using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task2.V1.Lib
{
    public class DataService : ISprint3Task2V1
    {
        public double GetSumSeries(int startValue, int stopValue)
        {
            double sum = 0;
            int i = startValue;

            do
            {
                sum += Math.Sin(i) * Math.Pow(1.0 / 2, 2);
                i++;
            }
            while (i <= stopValue);

            return Math.Round(sum, 3);
        }
    }
}
