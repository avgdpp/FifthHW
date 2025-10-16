using HWTumakov.Classes;
namespace HomeWork
{
    class Program
    {
        static void Main()
        {
            //упражнение 6.1
            Console.WriteLine("введите имя файла");
            string fileName = Console.ReadLine();
            if (File.Exists($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\{fileName}"))
            {
                FileReader.Counter(FileReader.ReadFile(fileName));
            }
            else
            {
                Console.WriteLine($"файла с именем {fileName} не существует");
            }
            //упражнение 6.2
            Console.WriteLine("введите количество столбцов и строк или оставьте строчку пустой, если хотите инихиализировать рандомную матрицу");
            uint order = 0;
            if (!uint.TryParse(Console.ReadLine(), out order))
            {
                Console.WriteLine("данные введены некоректно/значения слишком большие, матрицы будут инифиализированны с рандомными значениями");
                order = (byte)new Random().Next();
            }
            long[,] matrix11 = MatrixsOperations.MatrixInit(order);
            long[,] matrix12 = MatrixsOperations.MatrixInit(order);
            MatrixsOperations.MatrixOut(matrix11, matrix12, order);
            // Упражнение 6.3
            byte mounth = 12;
            byte day = 30;
            TemperatureAnalysis.OutPut(mounth, day);
            // домашнее задание 6.1
            if (File.Exists($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\{fileName}"))
            {
                FileReader.CounterCE(FileReader.ReadFileCE(fileName));
            }
            else
            {
                Console.WriteLine($"файла с именем {fileName} не существует");
            }
            // домашнее задание 6.2
            Console.WriteLine("введите количество столбцов и строк или оставьте строчку пустой, если хотите инихиализировать рандомную матрицу");
            if (!uint.TryParse(Console.ReadLine(), out order))
            {
                Console.WriteLine("данные введены некоректно/значения слишком большие, матрицы будут инифиализированны с рандомными значениями");
                order = (byte)new Random().Next();
            }
            LinkedList<LinkedList<long>> matrix21 = MatrixsOperations.MatrixInitCE(order);
            LinkedList<LinkedList<long>> matrix22 = MatrixsOperations.MatrixInitCE(order);
            MatrixsOperations.MatrixOutCE(matrix21, matrix22, order);
            // домашнее задание 6.3
            TemperatureAnalysis.OutPutCE(30);
        }
    }
}