using System;
using System.Diagnostics.SymbolStore;
namespace upgift5

{
    class program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("skriv in ett heltal");
            int tal1 = int.Parse(Console.ReadLine());

            while (true)
            {
                Console.WriteLine("svill du skriva ett heltal till? (j/n)");
                string svar = Console.ReadLine();   

                if (svar != "j")
                {
                    break;
                }

                Console.WriteLine("skriv in ett heltal");
                int tal2 = int.Parse(Console.ReadLine());


                if (tal2 > tal1)
                {
                    tal1 = tal2;
                }
                
            }
            Console.WriteLine();
            Console.WriteLine("ditt största heltal var: " + tal1);
            Console.WriteLine(" --Avslutade programm-- ");
        }

    }
}

