using System.Text;
using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.GorbatenkoKR.Sprint3.Task3.V4.Lib
{
    public class DataService : ISprint3Task3V4
    {
        public string DeleteCharInString(string value, char item)
        {
            StringBuilder result = new StringBuilder();

            foreach (char c in value)
            {
                if (c != item)
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }
    }
}
