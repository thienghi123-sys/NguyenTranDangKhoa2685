using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Tuan3
    {
        public int n; // Số lượng đỉnh
        public int u; // Số lượng đỉnh u
        public int v; // Số lượng đỉnh V
        public LinkedList<int>[] graph; // Danh sách kề sử dụng LinkedList

        public Tuan3() { }

        public Tuan3(int n)
        {
            this.n = n;// Lưu số lượng đỉnh (n) của đồ thị
            graph = new LinkedList<int>[n + 1];// Tạo một mảng các LinkedList với n phần tử
            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<int>();// Khởi tạo LinkedList rỗng cho từng đỉnh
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
        public void BFS (int s)
        {
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];
            // Hàng đợi cho BFS
            Queue<int> queue = new Queue<int>();

            //ds dinh lien thong
            List<int> path = new List<int>();

            visited[s] = true;// Đánh dấu đỉnh s đã được thăm
            queue.Enqueue(s);// Đưa đỉnh bắt đầu vào hàng đợi

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();  // Lấy đỉnh đầu hàng đợi ra

                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])// Nếu đỉnh này chưa được thăm
                    {
                        visited[neighbor] = true;// Đánh dấu đã thăm
                        queue.Enqueue(neighbor);// Thêm vào hàng đợi
                        path.Add(neighbor);
                    }
                }
            }

            Console.WriteLine("So dinh {0}\n{1}", path.Count, string.Join(" ", path));
        }
        public void FindPathBFS(int u,int v)
        {
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];
            // Hàng đợi cho BFS
            Queue<int> queue = new Queue<int>();
            //lưu vết đường đi
            int[] parent = new int[n + 1];

            //ds dinh lien thong
            List<int> path = new List<int>();
            parent[u] = -1;
            visited[u] = true;// Đánh dấu đỉnh s đã được thăm
            queue.Enqueue(u);// Đưa đỉnh bắt đầu vào hàng đợi

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();  // Lấy đỉnh đầu hàng đợi ra
                if (node == v)
                {
                    break;
                }
                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])// Nếu đỉnh này chưa được thăm
                    {
                        visited[neighbor] = true;// Đánh dấu đã thăm
                        queue.Enqueue(neighbor);// Thêm vào hàng đợi
                                                //3 : 4
                        parent[neighbor] = node;
                    }
                }
            }
            if (!visited[v])
            {
                Console.WriteLine("Không tồn tại đường đi");
                return;
            }

            //truy vet lai duong dan da luu
            for (int i = v; i != -1; i = parent[i])
            {
                path.Add(i);
            }
            Console.WriteLine("So dinh {0}\n{1}", path.Count, string.Join(" ", path));
        }
        public void BFS(int s, bool[]visited)
        {
            // Hàng đợi cho BFS
            Queue<int> queue = new Queue<int>();

            //ds dinh lien thong
            List<int> path = new List<int>();

            visited[s] = true;// Đánh dấu đỉnh s đã được thăm
            queue.Enqueue(s);// Đưa đỉnh bắt đầu vào hàng đợi

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();  // Lấy đỉnh đầu hàng đợi ra

                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])// Nếu đỉnh này chưa được thăm
                    {
                        visited[neighbor] = true;// Đánh dấu đã thăm
                        queue.Enqueue(neighbor);// Thêm vào hàng đợi
                        path.Add(neighbor);
                    }
                }
            }

            //Console.WriteLine("So dinh {0}\n{1}", path.Count, string.Join(" ", path));
        }
        public bool IsConnected()
        {
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];
            int v = 1;
            BFS(v, visited);

            for (int i = 1; i < n + 1; i++)
            {
                if (!visited[i])
                {
                    return false;
                }

            }
            return true;
        }
        public int CountConnectedComponents()
        {
            int count = 0;
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];

            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    count++;
                    BFS(i, visited);
                }
            }
            return count;
        }
        public List<int> CheckBFS(int s, bool[] visited)
        {
            // Hàng đợi cho BFS
            Queue<int> queue = new Queue<int>();

            //ds dinh lien thong
            List<int> path = new List<int>();

            visited[s] = true;// Đánh dấu đỉnh s đã được thăm
            queue.Enqueue(s);// Đưa đỉnh bắt đầu vào hàng đợi
            
            while (queue.Count > 0)
            {
                int node = queue.Dequeue();  // Lấy đỉnh đầu hàng đợi ra
                path.Add(node);
                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])// Nếu đỉnh này chưa được thăm
                    {
                        visited[neighbor] = true;// Đánh dấu đã thăm
                        queue.Enqueue(neighbor);// Thêm vào hàng đợi
                        //path.Add(neighbor);
                    }
                }
            }

            return path;    
        }
        public void FindConnectedComponents()
        {
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];
            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    Console.WriteLine("Mien LT: \n");
                    Console.WriteLine(string.Join(" ", CheckBFS(i, visited)));
                    Console.WriteLine();
                }
            }
        }
        public bool IsBridge(int u, int v)
        {
            // Đánh dấu đỉnh đã thăm
            bool[] visited = new bool[n + 1];
            // Hàng đợi cho BFS
            Queue<int> queue = new Queue<int>();
            //lưu vết đường đi
            visited[u] = true;// Đánh dấu đỉnh s đã được thăm
            queue.Enqueue(u);// Đưa đỉnh bắt đầu vào hàng đợi

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();  // Lấy đỉnh đầu hàng đợi ra
                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor] && (node != u || neighbor != v))// Nếu đỉnh này chưa được thăm
                    {
                        visited[neighbor] = true;// Đánh dấu đã thăm
                        queue.Enqueue(neighbor);// Thêm vào hàng đợi
                    }
                }
            }
            return !visited[v];
        }
        public int CountConnectedComponents(bool[] visited)
        {
            int count = 0;

            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    count++;
                    BFS(i, visited);
                }
            }
            return count;
        }
        public bool CheckCutVertice(int u)
        {
            bool[] visited = new bool[n + 1];
            int count1 = 0; int count2 = 0;
            //Dem mien lien thong
            count1 = CountConnectedComponents(visited);
            //reset trang thai dinh
            visited = new bool[n + 1];
            //xoa dinh u
            visited[u] = true;

            //Dem mien lien thong
            count2 = CountConnectedComponents(visited);
            if (count2 > count1)
            {
                return true;
            }
            return false;
        }
    }
}
