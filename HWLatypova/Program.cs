using System.Linq;
using System.Collections.Generic;
using System.IO;
using HWLatypova.Classes;
using HWLatypova.Structs;

namespace HomeWork
{
    class Program
    {
        static void Main()
        {
            //1
            List<string> lib = new List<string>();
            byte count = 32;
            string directory = $@"{Directory.GetCurrentDirectory()}\\..\\..\\..\pngs";
            for (int i = 0; i < count; i++)
            {
                lib.Add($"{directory}\\{i + 1}.png");
                lib.Add($"{directory}\\{i + 1}.png");
            }
            Console.WriteLine("по порядку");
            PngsShafler.Writer(lib);
            lib = lib.OrderBy(x => new Random().Next()).ToList();
            Console.WriteLine("вперемешку");
            PngsShafler.Writer(lib);
            //2
            Students.CommandReader();

        }
    }
}