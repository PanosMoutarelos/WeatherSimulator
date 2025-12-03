using System.Runtime.CompilerServices;

namespace WeatherStationSimulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the number of days to simulate: ");
            int days = int.Parse(Console.ReadLine());

            int[] temperature = new int[days];
            string[] conditions = { "Sunny", "Rainy", "Cloudy", "Snowy" };
            string[] weatherconditions = new string[days];

            Random random = new Random();

            for (int i = 0; i < days; i++) {
                temperature[i] = random.Next(-10, 40);
                weatherconditions[i] = conditions[random.Next(conditions.Length)];
            }


            Console.WriteLine($"Average Temperature is: {calculateAverage(temperature)}");
            Console.WriteLine($"The minimum temperature is: {temperature.Min()}");
            Console.WriteLine($"The maximum temperature is: {temperature.Max()}");
            Console.WriteLine($"The most common condition is: {MostCommonCondition(weatherconditions)}");

            Console.ReadKey();

        }

        static string MostCommonCondition(string[] conditions) {

            int count = 0;
            string mostCommon = conditions[0];
            
            for(int i = 0; i<conditions.Length; i++ )
            {
                int tempCount = 0;

                for (int j = 0; j < conditions.Length; j++)
                {

                    if (conditions[j] == conditions[i])
                    {
                        tempCount++;
                    }
                
                }

                if (tempCount > count)
                {
                    count = tempCount;

                    mostCommon = conditions[i];
                
                }

            }

            return mostCommon;

        } 

        static double calculateAverage(int[] temperature)
        {
            double sum = 0;

            foreach (int i in temperature)
            {
                sum += i;

            }
            double average = sum / temperature.Length;

            return average;
        }
    }
}
