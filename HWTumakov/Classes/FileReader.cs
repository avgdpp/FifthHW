using System.Collections.Generic;
namespace HWTumakov.Classes
{
    internal class FileReader
    {
        public static char[] ReadFile(string fileName)
        {
            string text = File.ReadAllText($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\{fileName}").ToLower();
            Console.WriteLine(text);
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                result[i] = text[i];
            }
            return result;
        }
        public static List<char> ReadFileCE(string fileName)
        {
            string text = File.ReadAllText($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\{fileName}").ToLower();
            Console.WriteLine(text);
            List<char> result = new List<char>();
            foreach(char word in text)
            {
                result.Add(word);
            }
            return result;
        }

        public static void Counter(char[] chars)
        {
            string vowels = "аеёиоуыэюяeyuioa";
            string consanats = "йцкнгшщзхъфвпрлджчсмтьбqwrtpsdfghjklzxcvbnm";
            int counterConsanats = 0;
            int counterVowels = 0;
            foreach (char word in chars)
            {
                counterVowels += vowels.Contains(word) ? 1 : 0;
                counterConsanats += consanats.Contains(word) ? 1 : 0;
            }
            Console.WriteLine($"в файле содержится {counterVowels} согласных и {counterConsanats} гласных букв");
        }
        public static void CounterCE(List<char> chars)
        {
            string vowels = "аеёиоуыэюяeyuioa";
            string consanats = "йцкнгшщзхъфвпрлджчсмтьбqwrtpsdfghjklzxcvbnm";
            int counterConsanats = 0;
            int counterVowels = 0;
            foreach (char word in chars)
            {
                counterVowels += vowels.Contains(word) ? 1 : 0;
                counterConsanats += consanats.Contains(word) ? 1 : 0;
            }
            Console.WriteLine($"в файле содержится {counterVowels} согласных и {counterConsanats} гласных букв");
        }
    }
}
