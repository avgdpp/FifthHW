using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
namespace HWTumakov.Classes
{
    internal class TemperatureAnalysis
    {
        public static sbyte[,] TemperatureInit(byte mounth, byte days)
        {
            sbyte[,] result = new sbyte[mounth, days];
            for (int m  = 0; m < mounth; m++)
            {
                for (int d = 0; d < days; d++)
                {
                    int flag = new Random().Next(2);
                    if (flag == 1)
                    {
                        result[m, d] = (sbyte)new Random().Next(0, 56);
                    }
                    else
                    {
                        result[m, d] = (sbyte)(-1 * new Random().Next(1, 83));
                    }
                }
            }
            return result;
        }
        public static float[,] Sort(float[,] array, byte mounth)
        {
            float[] elements = new float[mounth];
            float[,] sortedDoubleDimension = new float[mounth, 2];
            for (int i = 0; i < mounth; i++)
            {
                elements[i] = array[i, 1];
            }
            Array.Sort(elements);
            for (int i = 0; i < mounth; i++)
            {
                for (int j = 0; j < mounth; j++)
                {
                    if (elements[i] == array[j, 1])
                    {
                        if (i >= 1 && sortedDoubleDimension[i - 1, 0] != array[j, 0])
                        {
                            sortedDoubleDimension[i, 0] = array[j, 0];
                            sortedDoubleDimension[i, 1] = array[j, 1];
                            break;
                        }
                        else if (i < 1)
                        {
                            sortedDoubleDimension[i, 0] = array[j, 0];
                            sortedDoubleDimension[i, 1] = array[j, 1];
                            break;
                        }
                    }
                }
            }
            return sortedDoubleDimension;
        }

        public static float[,] TemperatureCounter(sbyte[,] temperature, byte mounth, byte day)
        {
            float[,] result = new float[mounth, 2];
            for (int m = 0; m < mounth; m++)
            {
                float sum = 0;
                for (int d = 0; d < day; d++)
                {
                    sum += temperature[m, d];
                }
                result[m, 0] = m + 1;
                result[m, 1] = sum / day;
            }
            return Sort(result, mounth);
        }
        public static void Write(float[,] array, byte mounth)
        {
            for (int i = 0; i  < mounth; i++)
            {
                Console.WriteLine ($"номер месяца - {array[i, 0]}, авг температура : {array[i, 1]}");
            }
        }

        public static void OutPut(byte mounth, byte day)
        {
            Write(TemperatureCounter(TemperatureInit(mounth, day), mounth, day), mounth);
        }

        public static Dictionary<string, List<sbyte>> TemperatureInitCE(byte day)
        {
            Dictionary<string, List<sbyte>> temperature = new Dictionary<string, List<sbyte>>()
            {
                ["январь"] = [],
                ["февраль"] = [],
                ["март"] = [],
                ["апрель"] = [],
                ["май"] = [],
                ["июнь"] = [],
                ["июль"] = [],
                ["август"] = [],
                ["сентябрь"] = [],
                ["октрябрь"] = [],
                ["ноябрь"] = [],
                ["декабрь"] = []
            };
            foreach (string key in temperature.Keys)
            {
                for (int i = 0; i < day; i++)
                {
                    int flag = new Random().Next(2);
                    if (flag == 1)
                    {
                        temperature[key].Add((sbyte)new Random().Next(57));
                    }
                    else
                    {
                        temperature[key].Add((sbyte)(-1 * new Random().Next(1, 83)));
                    }
                }
            }
            return temperature;
        }
        public static Dictionary<string, float> TemperatureCounterCE(Dictionary<string, List<sbyte>> temperature, byte day)
        {
            Dictionary<string, float> result = new Dictionary<string, float>()
            {
                ["январь"] = 0,
                ["февраль"] = 0,
                ["март"] = 0,
                ["апрель"] = 0,
                ["май"] = 0,
                ["июнь"] = 0,
                ["июль"] = 0,
                ["август"] = 0,
                ["сентябрь"] = 0,
                ["октрябрь"] = 0,
                ["ноябрь"] = 0,
                ["декабрь"] = 0
            };
            foreach (string key in temperature.Keys)
            {
                result[key] = temperature[key].Sum(x => x) / day;
            }
            return result.OrderBy(elem => elem.Value).ToDictionary(elem => elem.Key, elem => elem.Value);
        }
        public static void OutPutCE(byte day)
        {
            foreach (KeyValuePair<string, float> elem in TemperatureCounterCE(TemperatureInitCE(day), day))
            {
                Console.WriteLine(elem);
            }
        }
    }
}
