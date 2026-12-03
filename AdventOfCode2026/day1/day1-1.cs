namespace AdventOfCode2026.day1
{
    internal class Day1_1
    {
        public static HashSet<int> input = new HashSet<int>();
        public static Dictionary<int, int> antal = new Dictionary<int, int>();
        static void Main(string[] args)
        {
            long svar;
            int[] lines = File.ReadAllLines("day1/input/input.txt").Select(int.Parse).ToArray();
            foreach (int num in lines)
            {
                input.Add(num);
            }


            foreach (int num in lines)
            {

                //Kolla hur många gånger varje existerar och lägg till i listan

                    if (antal.ContainsKey(num))
                    {
                        antal[num]++;
                    }
                    else
                    {
                        antal[num] = 1;
                    
                }
            }
            List<(int id, int antal)> sorterad = antal.OrderByDescending(x => x.Value).Select(x => (x.Key, x.Value)).ToList();

            svar = (long)sorterad[0].id * sorterad[1].id * sorterad[2].id;
            Console.WriteLine("Part1: " + svar);

            sorterad = antal.OrderBy(x => x.Value).Select(x => (x.Key, x.Value)).ToList();
            svar = (long)sorterad[0].id * sorterad[1].id * sorterad[2].id;
            Console.WriteLine("Part2: " + svar);


        }
    }
}
