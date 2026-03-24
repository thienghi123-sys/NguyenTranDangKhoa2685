using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Tuan5
    {
        public int n; // Số lượng đỉnh
        public int u; // Số lượng đỉnh u
        public int v; // Số lượng đỉnh V
        public LinkedList<int>[] graph; // Danh sách kề sử dụng LinkedList

        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("sai");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            n = int.Parse(listLines[0]);
            graph = new LinkedList<int>[n + 1];
            for (int i = 1; i <= n; ++i)
            {
                graph[i] = new LinkedList<int>();
                if (i >= listLines.Length)
                {
                    continue;
                }
                string[] subs = listLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subs)
                {
                    graph[i].AddLast(int.Parse(sub));
                }
            }
            return true;
        }
        public bool ReadMatrix2(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("sai");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            n = int.Parse(listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0]);
            u = int.Parse(listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[1]);
            graph = new LinkedList<int>[n + 1];
            for (int i = 1; i <= n; ++i)
            {
                graph[i] = new LinkedList<int>();
                if (i >= listLines.Length)
                {
                    continue;
                }
                string[] subs = listLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subs)
                {
                    graph[i].AddLast(int.Parse(sub));
                }
            }
            return true;
        }
        public bool ReadMatrix3(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("sai");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            n = int.Parse(listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0]);
            u = int.Parse(listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[1]);
            v = int.Parse(listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[2]);
            graph = new LinkedList<int>[n + 1];
            for (int i = 1; i <= n; ++i)
            {
                graph[i] = new LinkedList<int>();
                if (i >= listLines.Length)
                {
                    continue;
                }
                string[] subs = listLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subs)
                {
                    graph[i].AddLast(int.Parse(sub));
                }
            }
            return true;
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                foreach (var neighbor in graph[i])
                {
                    s += neighbor + " ";
                }
                s += "\n";
            }
            return s;
        }

        public List<int> DFS(int u)
        {
            bool[] visited = new bool[graph.Length];
            Stack<int> stack = new Stack<int>();
            List<int> path = new List<int>();
            int[] parent = new int[n + 1]; // Lưu vết đường đi
                                           // Đẩy đỉnh bắt đầu vào stack
            stack.Push(u);
            visited[u] = true;
            parent[u] = -1;
            while (stack.Count > 0)
            {
                int node = stack.Pop();

                // Duyệt qua các đỉnh kề của v và đẩy vào stack nếu chưa được thăm
                foreach (var neighbor in graph[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        stack.Push(node);
                        stack.Push(neighbor);

                        path.Add(neighbor);

                        break;
                    }
                }
            }
            return path;

        }
        public void PathDFS(int u, int v)
        {
            bool[] visited = new bool[graph.Length];
            Stack<int> stack = new Stack<int>();
            List<int> path = new List<int>();
            int[] parent = new int[n + 1]; // Lưu vết đường đi
                                           // Đẩy đỉnh bắt đầu vào stack
            stack.Push(u);
            visited[u] = true;
            parent[u] = -1;
            while (stack.Count > 0)
            {
                int node = stack.Pop();

                // Duyệt qua các đỉnh kề của v và đẩy vào stack nếu chưa được thăm
                foreach (var neighbor in graph[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        stack.Push(node);
                        stack.Push(neighbor);

                        parent[neighbor] = node;

                        break;
                    }
                }
            }
            // Kiểm tra xem có đường đi đến v không
            if (!visited[v])
            {
                Console.WriteLine($"Khong co duong di tu {u} den {v}");
                return;
            }

            // Truy vết lại đường đi từ v về u
            for (int at = v; at != -1; at = parent[at])
            {
                path.Add(at);
            }
            path.Reverse(); // Đảo ngược để có đường đi từ u -> v

            Console.WriteLine("Duong di ngan nhat tu " + u + " den " + v + ": " + string.Join(" ", path));

        }
    }
}
