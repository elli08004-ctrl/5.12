using System;
namespace _5._12
{
    class Program
    {
        static void Main(string[] args)
        {
            Random slum = new Random();
            int antaltärningar = 5;
            int sidor = 5;
            int[] tärningsresult=new int[antaltärningar];
            bool[] låsta = new bool[antaltärningar];
            bool allalåsta = false;

            for(int i = 0; i<antaltärningar; i++)
            {
                tärningsresult[i] = 0;
                låsta[i] = false;
            }

            while (allalåsta ==false)
            {
                for(int i = 0;i<antaltärningar ;i++)
                {
                    if(låsta[i] ==false)
                    {
                        tärningsresult[i] = slum.Next(1, sidor+1);
                    }
                }

                Console.WriteLine("Här är tärningsresultatet:");
                for(int i = 0; i < antaltärningar; i++)
                {
                    Console.Write($"Tärning {i + 1}: {tärningsresult[i]}");

                    if (låsta[i]==true)
                    {
                        Console.Write(" Låst");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
                Console.WriteLine("Vilka tärningar vill du låsa?");
                string lås = Console.ReadLine();
                string[] lås2 = lås.Split(' ');
                for(int i = 0; i<lås2.Length; i++)
                {
                    int nyttlås = int.Parse(lås2[i]) - 1;
                    låsta[nyttlås] = true;
                }
                allalåsta = true;
                for(int i = 0;i<antaltärningar; i++)
                {
                    if (låsta[i]==false)
                    {
                        allalåsta = false;
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("Alla dina tärninga är låsta.");
        }
    }
}