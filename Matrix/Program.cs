using System.Globalization;

namespace FirstTask
{
    public class Matrix
    {
        private double[,] data;
        public Matrix(double[,] input)
        {
            int r = input.GetLength(0);
            int c = input.GetLength(1);
            data = new double[r, c];
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    data[i, j] = input[i, j];
                }
            }
        }
        public int Rows { get { return data.GetLength(0); } }
        public int Cols { get { return data.GetLength(1); } }

        //-------------------------------------------------------------------------------------------------------------
        public double Determinant
        {
            get
            {
                if (Rows != Cols)
                {
                    throw new Exception("Ошибка: Определитель считается только для квадратных матриц!");
                }
                return Calculate(data);
            }
        }

        private double Calculate(double[,] m)
        {
            int n = m.GetLength(0);
            if (n == 1) return m[0, 0];
            if (n == 2) return m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0];

            double res = 0;
            for (int j = 0; j < n; j++)
            {
                double[,] minor = new double[n - 1, n - 1];
                for (int i = 1; i < n; i++)
                {
                    int mCol = 0;
                    for (int k = 0; k < n; k++)
                    {
                        if (k == j) continue;
                        minor[i - 1, mCol] = m[i, k];
                        mCol++;
                    }
                }
                double sign = (j % 2 == 0) ? 1 : -1;
                res = res + (sign * m[0, j] * Calculate(minor));
            }
            return res;
        }
        //-------------------------------------------------------------------------------------------------------------
        public static bool operator ==(Matrix a, Matrix b) { return a.Determinant == b.Determinant; }
        public static bool operator !=(Matrix a, Matrix b) { return a.Determinant != b.Determinant; }
        public static bool operator >(Matrix a, Matrix b) { return a.Determinant > b.Determinant; }
        public static bool operator <(Matrix a, Matrix b) { return a.Determinant < b.Determinant; }
        public static bool operator >=(Matrix a, Matrix b) { return a.Determinant >= b.Determinant; }
        public static bool operator <=(Matrix a, Matrix b) { return a.Determinant <= b.Determinant; }

        //--------------------------------------------------------------------------------------------------------------
        public static Matrix operator +(Matrix a, Matrix b)
        {
            double[,] res = new double[a.Rows, a.Cols];
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[i, j] = a.data[i, j] + b.data[i, j];
            return new Matrix(res);
        }

        public static Matrix operator ~(Matrix a)
        {
            double[,] res = new double[a.Cols, a.Rows];
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    res[j, i] = a.data[i, j];
            return new Matrix(res);
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            double[,] res = new double[a.Rows, b.Cols];
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < b.Cols; j++)
                    for (int k = 0; k < a.Cols; k++)
                        res[i, j] += a.data[i, k] * b.data[k, j];
            return new Matrix(res);
        }
        //--------------------------------------------------------------------------------------------------------------
        public static Matrix operator /(Matrix a, Matrix b)
        {
            double det = b.Determinant;
            if (det == 0) throw new Exception("Деление на ноль (определитель = 0)");

            int n = b.Rows;
            double[,] adj = new double[n, n]; // Матрица дополнений
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double[,] minor = new double[n - 1, n - 1];
                    int rM = 0;
                    for (int r = 0; r < n; r++)
                    {
                        if (r == i) continue;
                        int cM = 0;
                        for (int c = 0; c < n; c++)
                        {
                            if (c == j) continue;
                            minor[rM, cM] = b.data[r, c];
                            cM++;
                        }
                        rM++;
                    }
                    // AT + /det
                    double sign = ((i + j) % 2 == 0) ? 1 : -1;
                    adj[j, i] = (sign * b.Calculate(minor)) / det;
                }
            }
            return a * new Matrix(adj);
        }

        //--------------------------------------------------------------------------------------------------------------
        public override string ToString()
        {
            string res = "";
            for (int i = 0; i < Rows; i++)
            {
                res += "| ";
                for (int j = 0; j < Cols; j++)
                {
                    res += data[i, j].ToString("F2", CultureInfo.InvariantCulture) + " ";
                }
                res += "|\n";
            }
            return res;
        }
        public override bool Equals(object obj) { return false; }
        public override int GetHashCode() { return 0; }
    }

    class Program
    {
        static void Main()
        {
            double[,] arr1 = new double[2, 2];
            arr1[0, 0] = 1; arr1[0, 1] = 2;
            arr1[1, 0] = 3; arr1[1, 1] = 4;
            Matrix m1 = new Matrix(arr1);

            double[,] arr2 = new double[2, 2];
            arr2[0, 0] = 2; arr2[0, 1] = 0;
            arr2[1, 0] = 1; arr2[1, 1] = 2;
            Matrix m2 = new Matrix(arr2);

            Console.WriteLine("Матрица M1:\n" + m1);
            Console.WriteLine("Матрица M2:\n" + m2);

            Console.WriteLine("M1 + M2:\n" + (m1 + m2));
            Console.WriteLine("M1 * M2:\n" + (m1 * m2));
            Console.WriteLine("M1 / M2:\n" + (m1 / m2));
            Console.WriteLine("Транспонированная M1 (~M1):\n" + (~m1));

            Console.WriteLine("Определитель M1: " + m1.Determinant);
            Console.WriteLine("M1 > M2: " + (m1 > m2));
            Console.WriteLine("M1 == M2: " + (m1 == m2));

            double[,] data4 = new double[4, 4];
            data4[0, 0] = 1; data4[0, 1] = 0; data4[0, 2] = 2; data4[0, 3] = -1;
            data4[1, 0] = 3; data4[1, 1] = 0; data4[1, 2] = 0; data4[1, 3] = 5;
            data4[2, 0] = 2; data4[2, 1] = 1; data4[2, 2] = 4; data4[2, 3] = -3;
            data4[3, 0] = 1; data4[3, 1] = 0; data4[3, 2] = 5; data4[3, 3] = 0;

            Matrix m4 = new Matrix(data4);

            Console.WriteLine("Матрица 4x4:");
            Console.WriteLine(m4.ToString());

            double det = m4.Determinant;
            Console.WriteLine("Полученный определитель: " + det);
        }
    }
}