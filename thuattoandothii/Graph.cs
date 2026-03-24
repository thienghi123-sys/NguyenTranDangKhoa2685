using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Graph
    {
        const int MAX = 1000;
        public int n;
        public int[,] matrix;
        public Graph()
        {
            matrix = new int[MAX, MAX];
        }
        public void ReadMatrix(string path)
        {
            List<String> listDanhSach = new List<string>();
            try
            {
                using (StreamReader streamReader = new StreamReader(path))
                {
                    while (streamReader.Peek() >= 0)
                    {
                        listDanhSach.Add(streamReader.ReadLine().ToString());
                    }
                }
                n = int.Parse(listDanhSach[0].ToString());
                int row = 0, col = 0;
                for (int i = 1; i <= n; i++)
                {
                    foreach (var item in listDanhSach[i].ToString())
                    {
                        if (item != ' ')
                        {
                            matrix[row, col] = int.Parse(item.ToString());
                            col++;
                        }
                    }
                    col = 0;
                    row++;
                }
            }
            catch (IOException ex)
            {
            }
        }
        public override string ToString()
        {
            string s = " ";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    s += matrix[i, j] + " ";
                }
                s += "\n";
            }
            return s;
        }
        public void SaveMatrix(string path, string chuoi)
        {
            File.AppendAllText(path, "\n" + chuoi);
        }
        public string DegreeGraph()
        {
            string s = " ";
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j] == 1)
                    {
                        sum++;
                    }
                }
                s += sum + " ";
                sum = 0;
            }
            return s;
        }

        public string DegreeDiGraph()
        {
            string s = "";
            int sumOutDeg = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j] == 1)
                    {
                        sumOutDeg++;
                    }
                }
                s += SumInDeg(i) + " " + sumOutDeg + "\n";
                sumOutDeg = 0;
            }
            return s;
        }

        private int SumInDeg(int col)
        {
            int sumInDeg = 0;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, col] == 1)
                {
                    sumInDeg++;
                }
            }
            return sumInDeg;
        }
    }
}
