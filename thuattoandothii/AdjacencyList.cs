using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class AdjacencyList
    {
        public int n;
        public LinkedList<int>[] list;
        public AdjacencyList() { }
        public AdjacencyList(int n)
        {
            this.n = n;
            list = new LinkedList<int>[n+1];
            for (int i = 1; i <= n; i++)
            {
                list[i] = new LinkedList<int>();
            }
        }
       
        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("sai");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            n = int.Parse(listLines[0]);
            list = new LinkedList<int>[n + 1];
            for (int i = 1; i <= n; ++i)
            {
                list[i] = new LinkedList<int>();
                if (i >= listLines.Length)
                {
                    continue;
                }
                string[] subs = listLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subs)
                {
                    list[i].AddLast(int.Parse(sub));
                }
            }
            return true;
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                foreach (var neighbor in list[i])
                {
                    s += neighbor + " ";
                }
                s += "\n";
            }
            return s;
        }
        public int[] InDegreeGraph()
        {
            int[] inDegree = new int[n + 1];
            // Tính bậc vào cho từng đỉnh
            for (int i = 1; i <= n; i++)
            {
                foreach (var neighbor in list[i])
                {
                    inDegree[neighbor]++; // Tăng bậc vào cho đỉnh đích
                }
            }
            return inDegree;
        }

        public string DegreeGraph()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                s += list[i].Count + " ";
            }
            return s;
        }
        //Tìm bồn chứa
        public List<int> FindSinks()
        {
            List<int> sinks = new List<int>();
            int[] inDegree = InDegreeGraph();
            // Duyệt qua danh sách kề
            for (int i = 1; i <= n; i++)
            {
                if (list[i].Count == 0 && inDegree[i] > 0) // LinkedList của đỉnh i rỗng
                {
                    sinks.Add(i); // Đỉnh i là bồn chứa
                }
            }

            return sinks;
        }
        public void SaveMatrix(string path, string chuoi)
        {
            File.AppendAllText(path, "\n" + chuoi);
        }
    }
}
