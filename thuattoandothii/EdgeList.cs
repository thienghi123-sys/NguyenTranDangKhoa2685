using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class EdgeList
    {
        public int n;
        public int m;
        public List<Tuple<int, int>> edges;
        public EdgeList()
        {
            
        }
        public EdgeList(int n)
        {
            this.n = n;
            this.m = m;
            edges = new List<Tuple<int, int>>();
        }
        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("lỗi rồi bà con ơi");
                return false;
            }
            string[] lines = File.ReadAllLines(path);
            string[] firstLine = lines[0].Split(' ');
            n = int.Parse(firstLine[0]);
            m = int.Parse(firstLine[1]);
            edges = new List<Tuple<int, int>>();
            for (int i = 1; i <= m; ++i)
            {
                string[] parts = lines[i].Split(' ');
                int u = int.Parse(parts[0]);
                int v = int.Parse(parts[1]);
                edges.Add(new Tuple<int, int>(u, v));
            }
            return true;
        }

        public override string ToString()
        {
            string result = "";
            foreach (var edge in edges)
            {
                result += edge.Item1 + " " + edge.Item2 + "\n";
            }
            return result;
        }
        public int[] DegreeGraph()
        {
            int[] degrees = new int[n + 1];
            foreach (var edge in edges)
            {
                degrees[edge.Item1]++;
                degrees[edge.Item2]++;
            }
            return degrees;
        }
        public string PrintDegrees()
        {
            string s = "";
            int[] degrees = DegreeGraph();
            for (int i = 1; i <= n; i++)
            {
                s += degrees[i] + " ";
            }
            return s;
        }
        public void SaveMatrix(string path, string chuoi)
        {
            File.AppendAllText(path, "\n" + chuoi);
        }
    }
}
