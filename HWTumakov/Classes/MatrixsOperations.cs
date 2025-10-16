using System.Collections.Generic;
namespace HWTumakov.Classes
{
    internal class MatrixsOperations
    {
        public static void MatrixOut(long[,] matrix1,long[,] matrix2, uint order)
        {
            MatrixWrite(MatrixProduct(matrix1, matrix2, order), order);
        }
        public static void MatrixWrite(long[,] matrix, uint order)
        {
            for (int i = 0; i < order; i++)
            {
                for (int j = 0; j < order; j++)
                {
                    Console.Write($"{matrix[i, j]} ");
                }
                Console.WriteLine();
            }
        }


        public static long[,] MatrixInit(uint order)
        {
            long[,] matrix = new long[order, order];
            for (int i = 0; i < order; i++)
            {
                for (int j = 0; j < order; j++)
                {
                    matrix[i, j] = new Random().Next();
                }
            }
            return matrix;
        }

        public static long MatrixsElem(int i, int j, long[,] matrix1, long[,] matrix2, uint order)
        {
            long result = 0;
            for (int x = 0; x < order; x++)
            {
                result += matrix1[i, x] * matrix2[x, j];
            }
            return result;
        }
        public static long[,] MatrixProduct(long[,] matrix1, long[,] matrix2, uint order)
        {
            long[,] result = new long[order, order];
            for (int i = 0; i < order; i++)
            {
                for (int j = 0; j < order; j++)
                {
                    result[i, j] = MatrixsElem(i, j, matrix1, matrix2, order);
                }
            }
            return result;
        }

        public static LinkedList<LinkedList<long>> MatrixInitCE(uint order)
        {
            LinkedList<LinkedList<long>> matrix = new LinkedList<LinkedList<long>>();
            LinkedList<long> row;
            for (int i = 0; i < order; i++)
            {
                row = new LinkedList<long>();
                for (int j = 0; j < order; j++)
                {
                    row.AddLast(new Random().Next());
                }
                matrix.AddLast(row);
            }
            return matrix;
        }
        public static LinkedList<LinkedList<long>> MatrixProductCE(LinkedList<LinkedList<long>> matrix1, LinkedList<LinkedList<long>> matrix2, uint order)
        {
            LinkedList<LinkedList<long>> result = new LinkedList<LinkedList<long>>();
            LinkedList<long> row;
            for (int i = 0; i < order; i++)
            {
                row = new LinkedList<long>();
                for (int j = 0; j < order; j++)
                {
                    row.AddLast(MatrixsElemCE(matrix1, matrix2, order, i, j));
                }
                result.AddLast(row);
            }
            return result;
        }
        public static long MatrixsElemCE(LinkedList<LinkedList<long>> matrix1, LinkedList<LinkedList<long>>matrix2, uint order, int i, int j)
        {
            long result = 0;
            for (int x = 0; x < order; x++)
            {
                result += matrix1.ElementAt(i).ElementAt(x) * matrix2.ElementAt(x).ElementAt(i);
            }
            return result;
        }
        public static void MatrixWriteCE(LinkedList<LinkedList<long>> matrix)
        {
            foreach (LinkedList<long> row in matrix)
            {
                foreach (long elem in row)
                {
                    Console.WriteLine(string.Join(' ', elem));
                }
                Console.WriteLine();
            }
        }
        public static void MatrixOutCE(LinkedList<LinkedList<long>> matrix1, LinkedList<LinkedList<long>> matrix2, uint order)
        {
            MatrixWriteCE(MatrixProductCE(matrix1, matrix2, order));
        }
    }
}
