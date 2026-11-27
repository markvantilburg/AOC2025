using System;
using System.Collections.Generic;
using System.Text;

namespace aoc2024
{
    public class p2a
    {
        public static void solve()
        {
            string[] inputs = File.ReadAllLines(".\\aoc2024\\2024-2-real.txt");
            int countSafe = 0;

            foreach (var line in inputs)
            {
                string[] val = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                countSafe += IsSafe(val);
            }

            Console.WriteLine(countSafe);
        }

        public static int IsSafe(string[] val)
        {
            int temp = int.Parse(val[0]);
            bool increasing = false;
            bool decreasing = false;
            // Implementation for checking if a line is safe
            foreach (string x in val.Skip(1))
            {
                int check = int.Parse(x);
                if (temp > check && !increasing)
                {
                    increasing = true;
                }
                else if (temp < check && !decreasing)
                {
                    decreasing = true;
                }

                if (decreasing && increasing)
                {
                    return 0;
                }

                int diff = Math.Abs(temp - check);

                if (diff > 3 || diff == 0)
                {
                    return 0;
                }

                // set next in temp
                temp = int.Parse(x);
            }

            return 1;
        }
    }
}
