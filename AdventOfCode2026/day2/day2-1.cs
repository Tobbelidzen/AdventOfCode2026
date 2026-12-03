namespace AdventOfCode2026.day2
{
    internal class Day2_1
    {
        static void Main(string[] args)
        {
            string path = File.ReadAllText("day2/input/input.txt");
            string path2 = "rybvy";
            string waypoints = "roygbv";
            int steps = 0;
            int pos = 0;

            //Sortera listan med grejer längst från sig själv
            for (int i = 0; i < path.Length-1; i++)
            {
                char bokstav_nu = path[i];
                if (bokstav_nu != path[i+1])
                { 
                    for (int j = i+1; j < path.Length - 1; j++)
                    {
                        if(path[j] == path[i])
                        {
                            break;
                        }

                    }
                

            }

            for (int i = 0; i < path.Length; i++)
            {
                //FAIL!!! Prova med while din dummer..
                /*for (int j = pos; j < waypoints.Length; j++)
                {
                    steps++;


                    //Leta efter nästa bokstav
                    if (path[i] == waypoints[j])
                    {
                        //Sätt modulon var du slutade gå
                        pos = (j + 1) % waypoints.Length;
                        Console.WriteLine(steps);
                        break;
                    }
                    pos = j;

                }*/
                
                do
                {
                    steps++;
                    pos = (pos+1) % waypoints.Length;
                } while (path[i] != waypoints[pos]);

            }
            Console.WriteLine(steps);



        }
    }
}
