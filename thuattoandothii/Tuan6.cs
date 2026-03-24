using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Tuan6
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
        public bool IsBipartite()
        {
            //mang to mau
            int[] color = new int[n + 1];
            Array.Fill(color, -1);//-1 chua to mau
                                  //duyet tung dinh i
            for (int i = 1; i <= n; i++)
            {
                //neu i chua to mau
                if (color[i] == -1)
                {
                    //bat dau tim DFS cho dinh i voi mau =0
                    if (!DFS(i, color, 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        private bool DFS(int v, int[] color, int currentColor)
        {
            color[v] = currentColor;
            //xet cac dinh ke voi v
            foreach (int neighbor in graph[v])
            {
                //neu dinh ke chua to mau
                if (color[neighbor] == -1)
                {
                    //bat dau tim DFS cho dinh ke voi mau doi lap mau dang xet
                    //kiem tra neu false => khong phai bipartite
                    if (!DFS(neighbor, color, 1 - currentColor))
                    {
                        return false;
                    }
                }

                //neu dinh ke da to mau co cung mau voi dinh v=>fale
                else if (color[neighbor] == color[v])
                {
                    return false;
                }

            }
            return true;//do thi hai phia
        }
        public bool IsCyclic()
        {
            bool[] visited = new bool[n + 1];
            bool[] reVisited = new bool[n + 1];
            //Voi tung dinh i, tim DFS tu i xem co tao ra chu trinh
            for (int i = 1; i <= n; i++)
            {
                //Tao chu trinh return true
                if (IsCyclicRecal(i, visited, reVisited))
                {
                    return true;
                }
            }
            return false;
        }
        private bool IsCyclicRecal(int v, bool[] visited, bool[] reVisited)
        {
            //trong qua trinh duyet dfs cua dinh v
            //neu ton tai 1 dinh v true trong de quy return v
            if (reVisited[v])
            {
                return true;
            }
            //da di qua dinh v. dfs khong co v
            if (visited[v])
            {
                return false;
            }

            visited[v] = true;
            reVisited[v] = true;

            foreach (int u in graph[v])
            {
                //neu u chua di qua, tim nhanh dfs cua u xem co tao chu trinh
                if (IsCyclicRecal(u, visited, reVisited))
                {
                    return true;
                }
            }
            //duyet het nhanh v ma khong gap lai v thi di qua nhanh khac
            reVisited[v] = false;
            return false;
        }
        public void TopologicalSort()
        {
            //Duyet DFS, luu vao stack
            Stack<int> stack = new Stack<int>();//luu cac dinh sap xep
            if (IsCyclic())
            {
                Console.WriteLine("Do thi co chu trinh thi khong sap xep topo duoc");
                return;
            }
            bool[] visited = new bool[n + 1];//luu cac dinh da di qua
                                             //Xuat phat tu 1 diem chua di qua, duyet cay DFS cua dinh do, luu vao stak
            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    TopoSortRecal(i, visited, stack);
                }
            }
            //In duong dan cac dinh
            while (stack.Count > 0)
            {
                Console.Write(stack.Pop() + " ");
            }
        }
        private void TopoSortRecal(int v, bool[] visited, Stack<int> stack)
        {
            //danh dau v da di qua
            visited[v] = true;
            //goi dfs (mien lien thong) cua v
            foreach (int neighbor in graph[v])
            {
                if (!visited[neighbor])//chua di qua dinh ke
                {
                    TopoSortRecal(neighbor, visited, stack);
                }
            }
            //day mien do vao stack
            stack.Push(v);
        }
    }
}
