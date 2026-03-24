using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class Tuan8
    {
        public int n, m;
        public const int INF = 99;
        public int[,] graph;
        public int x, y, k;

        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File loi");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            string[] listLinesSub = listLines[0].Split(new char[] { ' ' },
                                    StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(listLinesSub[0]);

            m = int.Parse(listLinesSub[1]);
            x = int.Parse(listLinesSub[2]);
            y = int.Parse(listLinesSub[3]);

            graph = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                string[] subs = listLines[i + 1]
                                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < m; j++)
                {
                    graph[i, j] = int.Parse(subs[j]);
                }
            }
            return true;
        }
        public (int[,], int[,]) ReadMatrix2(string path)
        {

            string[] listLines = File.ReadAllLines(path);
            string[] listLinesSub = listLines[0].Split(new char[] { ' ' },
                            StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(listLinesSub[0]);

            m = int.Parse(listLinesSub[1]);
            k = int.Parse(listLinesSub[2]);


            int[,] drivingGraph = new int[n + 1, n + 1];
            int[,] walkingGraph = new int[n + 1, n + 1];

            for (int i = 1; i <= m; i++)//1 4 60 40
            {
                string[] subs = listLines[i].Split(new char[] { ' ' },
                                StringSplitOptions.RemoveEmptyEntries);
                drivingGraph[int.Parse(subs[0]), int.Parse(subs[1])] = int.Parse(subs[3]);
                drivingGraph[int.Parse(subs[1]), int.Parse(subs[0])] = int.Parse(subs[3]);

                walkingGraph[int.Parse(subs[0]), int.Parse(subs[1])] = int.Parse(subs[2]);
                walkingGraph[int.Parse(subs[1]), int.Parse(subs[0])] = int.Parse(subs[2]);
            }

            return (drivingGraph, walkingGraph);
        }
        public string PrintGraph(int[,] a)
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    s += String.Format("{0:00}", a[i, j]) + "      ";
                }
                s += "\n";
            }
            return s;
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    s += String.Format("{0:00}", graph[i, j]) + "      ";
                }
                s += "\n";
            }
            return s;
        }
        public int Dijkstra(int startX, int startY)//2 2
        {
            int[,] dist = new int[n, m];
            bool[,] visited = new bool[n, m];

            //Khởi tạo giá trị
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    dist[i, j] = int.MaxValue;

            dist[startX, startY] = graph[startX, startY];

            for (int count = 0; count < n * m - 1; count++)
            {
                int min = int.MaxValue, minX = -1, minY = -1;

                // Tìm ô chưa được xử lý với khoảng cách nhỏ nhất
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (!visited[i, j] && dist[i, j] <= min)
                        {
                            min = dist[i, j];
                            minX = i;
                            minY = j;
                        }
                    }
                }
                // Đánh dấu ô được chọn là đã xử lý
                visited[minX, minY] = true;

                // Cập nhật khoảng cách cho các ô xung quanh
                for (int k = -1; k <= 1; k++)
                {
                    for (int l = -1; l <= 1; l++)
                    {
                        if (Math.Abs(k) != Math.Abs(l))
                        { // Loại bỏ ô chéo và ô hiện tại
                            int i = minX + k, j = minY + l;
                            if (i >= 0 && i < n && j >= 0 && j < m)
                            {
                                if (!visited[i, j] && dist[minX, minY] != int.MaxValue && dist[minX, minY] + graph[i, j] < dist[i, j])
                                {
                                    dist[i, j] = dist[minX, minY] + graph[i, j];
                                }
                            }
                        }
                    }
                }

            }

            // Tìm khoảng cách nhỏ nhất đến biên
            int minPathToBorder = int.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (i == 0 || i == n - 1)//dau và cuoi
                {
                    for (int j = 0; j < m; j++)
                    {
                        minPathToBorder = Math.Min(minPathToBorder, dist[i, j]);
                    }
                }
                else
                {
                    minPathToBorder = Math.Min(minPathToBorder, Math.Min(dist[i, 0], dist[i, m - 1]));
                }
            }

            return minPathToBorder;


        }
        public int[] Dijkstra(int[,] graph, int start)
        {

            int[] dist = new int[n + 1];
            bool[] visited = new bool[n + 1];

            // Khởi tạo khoảng cách
            for (int i = 1; i <= n; i++)
                dist[i] = int.MaxValue;
            dist[start] = 0;

            for (int count = 0; count < n - 1; count++)
            {
                int min = int.MaxValue, u = -1;
                // Tìm nút chưa thăm và có khoảng cách nhỏ nhất
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && dist[i] < min)
                    {
                        min = dist[i];
                        u = i;
                    }
                }

                visited[u] = true;

                // Cập nhật khoảng cách cho các nút xung quanh
                for (int v = 1; v <= n; v++)
                {
                    if (!visited[v] && graph[u, v] != 0 && dist[u] != int.MaxValue && dist[u] + graph[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + graph[u, v];
                    }
                }
            }

            return dist;
        }
        public void Cau4(string path)
        {
            // Số lượng nút giao thông n
            int[,] walkingGraph, drivingGraph;

            (drivingGraph, walkingGraph) = ReadMatrix2(path);

            Console.WriteLine(PrintGraph(walkingGraph));
            Console.WriteLine(PrintGraph(drivingGraph));

            int source = 1; // Nhà Tuấn
            int destination = k; // Trường học, giả sử là nút số 3

            Console.WriteLine(destination);

            // Tính toán đường đi ngắn nhất bằng cách đi bộ từ nhà đến trường
            int[] walkingDistances = Dijkstra(walkingGraph, source);

            int total = walkingDistances[destination];

            Console.WriteLine("Tong thoi gian di bo: " + total);

            // Kiểm tra xem Tuấn có thể đến trường đúng giờ bằng cách đi bộ không
            if (total <= 59)
            {
                Console.WriteLine("Tuan the di bo den truong.");
                return;
            }

            // Tính toán đường đi ngắn nhất bằng ô tô từ nhà đến mọi nút và từ đó đi bộ đến trường
            bool canGo = false;
            int[] drivingDistances = Dijkstra(drivingGraph, source);//source = 1;

            for (int i = 1; i <= n; i++)
            {
                //Di bo tu node i đến trường
                int walkTime = Dijkstra(walkingGraph, i)[destination];

                int totalTime = drivingDistances[i] + walkTime;

                Console.WriteLine("di o to đến " + i + "= " + drivingDistances[i]);
                Console.WriteLine("duong di bo tu " + i + "= " + walkTime);

                if (i != destination && totalTime <= 59)
                {
                    Console.WriteLine($"Tuan co the den truong bang cach di o to den diem {i} và sau do di bo. Min {totalTime}");
                    canGo = true;
                    break;
                }
            }

            if (!canGo)
            {
                Console.WriteLine("Không có phương án nào để Tuấn có thể đến trường đúng giờ.");
            }
        }
    }
} 
