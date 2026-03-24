using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Tuan7
    {
        public int n; // Số lượng đỉnh
        public int e;//số cạnh
        LinkedList<Tuple<int, int>>[] graph;// Danh sách kề (đỉnh, trọng số)

        public int u;//đỉnh u
        public int v;//đỉnh v
        public int x;//đỉnh x

        public bool ReadMatrix4(string path)
        {

            if (!File.Exists(path))
            {
                Console.WriteLine("File lỗi");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            string[] listLinesSub = listLines[0].Split(new char[] { ' ' },
                                    StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(listLinesSub[0]);
            e = int.Parse(listLinesSub[1]);
            u = int.Parse(listLinesSub[2]);
            v = int.Parse(listLinesSub[3]);

            graph = new LinkedList<Tuple<int, int>>[n + 1];

            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<Tuple<int, int>>();
            }

            for (int i = 1; i <= e; i++)//đọc từng dòng của txt
            {

                string[] subs = listLines[i].Split(new char[] { ' ' },
                                StringSplitOptions.RemoveEmptyEntries);

                AddEdge(int.Parse(subs[0]), int.Parse(subs[1]), int.Parse(subs[2]));

            }

            return true;
        }
        public bool ReadMatrix5(string path)
        {

            if (!File.Exists(path))
            {
                Console.WriteLine("File lỗi");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            string[] listLinesSub = listLines[0].Split(new char[] { ' ' },
                                    StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(listLinesSub[0]);
            e = int.Parse(listLinesSub[1]);
            u = int.Parse(listLinesSub[2]);
            v = int.Parse(listLinesSub[3]);
            x = int.Parse(listLinesSub[4]);

            graph = new LinkedList<Tuple<int, int>>[n + 1];

            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<Tuple<int, int>>();
            }

            for (int i = 1; i <= e; i++)//đọc từng dòng của txt
            {

                string[] subs = listLines[i].Split(new char[] { ' ' },
                                StringSplitOptions.RemoveEmptyEntries);

                AddEdge(int.Parse(subs[0]), int.Parse(subs[1]), int.Parse(subs[2]));

            }

            return true;
        }
        public void AddEdge(int u, int v, int w)
        {
            graph[u].AddLast(new Tuple<int, int>(v, w));
            graph[v].AddLast(new Tuple<int, int>(u, w));//đồ thị vô hướng
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                foreach (var neighbor in graph[i])
                {
                    s += neighbor + " ";// Thêm từng đỉnh kề vào chuỗi
                }
                s += "\n";
            }
            return s;
        }
        public void Dijkstra(int u, int v)
        {
            int[] dist = new int[n + 1];    // Mảng lưu khoảng cách ngắn nhất
            int[] pre = new int[n + 1];     // Mảng lưu đỉnh trước đó
            bool[] visited = new bool[n + 1]; // Mảng trạng thái: false = chưa xét, true = đã xét

            // B1: Khởi tạo
            for (int i = 1; i <= n; i++)
            {
                dist[i] = int.MaxValue;
                pre[i] = -1; // -1
                visited[i] = false;
            }
            dist[u] = 0;

            // B2: Lặp qua tất cả các đỉnh
            for (int k = 1; k <= n; k++)
            {
                // Tìm đỉnh a chưa xét có dist[a] nhỏ nhất
                int a = -1;
                int min = int.MaxValue;
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && (dist[i] < min))
                    {
                        min = dist[i];
                        a = i;
                    }
                }
                //Nếu không tìm được đỉnh nào (tức các đỉnh còn lại không thể tới được)
                if (a == -1)
                    break; // Không có đường đi

                visited[a] = true; // Đánh dấu đã xét

                // Cập nhật khoảng cách của các đỉnh kề
                foreach (var neighbor in graph[a])
                {
                    int b = neighbor.Item1;
                    int weight = neighbor.Item2;

                    if (!visited[b] && dist[a] != int.MaxValue && dist[b] > dist[a] + weight)
                    {
                        dist[b] = dist[a] + weight;
                        pre[b] = a;
                    }
                }
            }
            //In độ dài đường đi
            Console.WriteLine(dist[v]);
            // Truy vết đường đi
            LinkedList<int> path = new LinkedList<int>();

            for (int i = v; i != -1; i = pre[i])
                path.AddFirst(i);

            Console.WriteLine(string.Join(" -> ", path));
        }

        public (int []dis, int[]pre) Dijkstra(int u)
        {
            int[] dist = new int[n + 1];    // Mảng lưu khoảng cách ngắn nhất
            int[] pre = new int[n + 1];     // Mảng lưu đỉnh trước đó
            bool[] visited = new bool[n + 1]; // Mảng trạng thái: false = chưa xét, true = đã xét

            // B1: Khởi tạo
            for (int i = 1; i <= n; i++)
            {
                dist[i] = int.MaxValue;
                pre[i] = -1; // -1
                visited[i] = false;
            }
            dist[u] = 0;

            // B2: Lặp qua tất cả các đỉnh
            for (int k = 1; k <= n; k++)
            {
                // Tìm đỉnh a chưa xét có dist[a] nhỏ nhất
                int a = -1;
                int min = int.MaxValue;
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && (dist[i] < min))
                    {
                        min = dist[i];
                        a = i;
                    }
                }
                //Nếu không tìm được đỉnh nào (tức các đỉnh còn lại không thể tới được)
                if (a == -1)
                    break; // Không có đường đi

                visited[a] = true; // Đánh dấu đã xét

                // Cập nhật khoảng cách của các đỉnh kề
                foreach (var neighbor in graph[a])
                {
                    int b = neighbor.Item1;
                    int weight = neighbor.Item2;

                    if (!visited[b] && dist[a] != int.MaxValue && dist[b] > dist[a] + weight)
                    {
                        dist[b] = dist[a] + weight;
                        pre[b] = a;
                    }
                }
            }
            return (dist, pre); 
        }
        //Ham truy vet
        public List<int> GetPath(int[] pre, int target)
        {
            List<int> path = new List<int>();
            for (int i = target; i != -1; i = pre[i])
            {
                path.Add(i);
            }
            path.Reverse();
            return path;
        }
        public void Cau2(int u, int v, int x)
        {
            var pathUx = Dijkstra(u);//u->x
            var pathXv = Dijkstra(x);//x->v

            //Tong kc:pathUx+ pathXv
            int c = pathUx.dis[x] + pathXv.dis[v];

            //Lay duong di
            List<int> path1 = GetPath(pathUx.pre, x);
            List<int> path2 = GetPath(pathXv.pre, v);
            //Loai 1 x
            if (path2.Count > 0)
            {
                path2.RemoveAt(0);
            }
            //ket hop 2 duong di lai
            List<int> pathfull = new List<int>(path1);
            pathfull.AddRange(path2);
            //In Tong kc
            Console.WriteLine(c);
            //In duong di
            Console.WriteLine(string.Join(" -> ", pathfull));
        }
    }
}
