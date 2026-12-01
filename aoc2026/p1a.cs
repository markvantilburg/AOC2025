using System.Numerics;

namespace aoc2026
{
    public class p1a
    {
        public static void solve()
        {
            string[] inputs = File.ReadAllLines(".\\aoc2026\\2026-1-real.txt");

            var byFrequency = inputs
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Select(g => new { Value = g.Key})
                .ToList();

            BigInteger total = 1;

            for (int i = 0; i < 3; i++)
            {
                //Console.WriteLine(byFrequency[i].Value);
                total *= int.Parse(byFrequency[i].Value);
            }

            Console.WriteLine(total);
        }
    }
}