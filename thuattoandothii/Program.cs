namespace thuattoandothii
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tuan8bai4();

        }
        static void Tuan1Bai1()
        {
            Console.WriteLine("Bai 1");
            string pathInput = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan1Bai1.txt";
            string pathOutput = @"K:\Out.txt";
            Graph g = new Graph();
            g.ReadMatrix(pathInput);
            Console.WriteLine(g);
            g.SaveMatrix(pathOutput, "Bai 1");
            g.SaveMatrix(pathOutput, g.n.ToString());
            g.SaveMatrix(pathOutput, g.DegreeGraph());
        }

        static void Tuan1Bai2()
        {
            Console.WriteLine("Bai 2");
            string pathInput = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan1Bai2.txt";
            string pathOutput = @"K:\Out.txt";
            Graph g = new Graph();
            g.ReadMatrix(pathInput);
            Console.WriteLine(g);
            g.SaveMatrix(pathOutput, "Bai 2");
            g.SaveMatrix(pathOutput, g.n.ToString());
            g.SaveMatrix(pathOutput, g.DegreeDiGraph());
        }

        static void Tuan1Bai3()
        {
            Console.WriteLine("Bai 3");
            string pathInput = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan1Bai3.txt";
            string pathOutput = @"K:\Out.txt";
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(pathInput);
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());
            list.SaveMatrix(pathOutput, "Bai 3");
            list.SaveMatrix(pathOutput, list.n.ToString());
            list.SaveMatrix(pathOutput, list.DegreeGraph());
        }

        static void Tuan1Bai4()
        {
            Console.WriteLine("Bai 4");
            string pathInput = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan1Bai4.txt";
            string pathOutput = @"K:\Out.txt";
            EdgeList list = new EdgeList();
            list.ReadMatrix(pathInput);
            Console.WriteLine("\n" + list.ToString());
            list.SaveMatrix(pathOutput, "Bai 4");
            list.SaveMatrix(pathOutput, list.n.ToString() + " " + list.m.ToString());
            list.SaveMatrix(pathOutput, list.PrintDegrees());
        }
        static void Tuan2Bai1()
        {
            Console.WriteLine("Bai 1 tuan 2");
            EdgeList list = new EdgeList();
            list.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan2Bai1.txt");
            Console.WriteLine(list);
            AdjacencyList adjacencyList = HamChuyenDoi.ConvertEdgListToAdjList(list);
            Console.WriteLine(adjacencyList);

        }
        static void Tuan2Bai2()
        {
            Console.WriteLine("Bai 2 tuan 2");
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan2Bai2.txt");
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());
            EdgeList edgeList = HamChuyenDoi.ConvertAdjListToEdgList(list);
            Console.WriteLine(edgeList);
        }
        static void Tuan2Bai3()
        {
            Console.WriteLine("Bai 3 tuan 2");
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan2Bai3.txt");
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());
            List<int> sinks = list.FindSinks();
            // In kết quả
            Console.WriteLine("Cac bon chua:");
            foreach (var sink in sinks)
            {
                Console.WriteLine(sink);
            }
        }
        static void Tuan2Bai4()
        {
            Console.WriteLine("Bai 4 tuan 2");
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan2Bai4.txt");
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());
            AdjacencyList transposedGraph = HamChuyenDoi.TransposeGraph(list);
            Console.WriteLine(transposedGraph.ToString());
        }
        static void Tuan2Bai5()
        {
            Console.WriteLine("Bai 5 tuan 2");
            string pathInput = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan2Bai5.txt";
            string pathOutput = @"K:\TrungBinhCanh.OUT";
            DoDaiTrungBinh solver = new DoDaiTrungBinh();
            solver.GiaiBaiTap(pathInput, pathOutput);
        }
        static void Tuan3Bai1()
        {
            Console.WriteLine("Bai 1 tuan 3");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix2(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan3bai1.txt");
            Console.WriteLine(tuan3.ToString());
            tuan3.BFS(tuan3.u);

        }
        static void Tuan3Bai2()
        {
            Console.WriteLine("Bai 2 tuan 3");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix3(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan3bai2.txt");
            Console.WriteLine(tuan3.ToString());
            tuan3.FindPathBFS(tuan3.u, tuan3.v);
        }
        static void Tuan3Bai3()
        {
            Console.WriteLine("Bai 3 tuan 3");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan3bai3.txt");
            Console.WriteLine(tuan3.ToString());
            Console.WriteLine(tuan3.IsConnected());

        }
        static void Tuan3Bai4()
        {
            Console.WriteLine("Bai 4 tuan 3");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan3bai4.txt");
            Console.WriteLine(tuan3.ToString());
            Console.WriteLine(tuan3.CountConnectedComponents());

        }
        static void Tuan4Bai1()
        {
            Console.WriteLine("Bai 1 tuan 4");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan4bai1.txt");
            Console.WriteLine(tuan3.ToString());
            tuan3.FindConnectedComponents();
        }
        static void Tuan4Bai2()
        {
            Console.WriteLine("Bai 2 tuan 4");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix3(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan4bai2.txt");
            Console.WriteLine(tuan3.ToString());
            Console.WriteLine(tuan3.IsBridge(tuan3.u, tuan3.v));

        }
        static void Tuan4Bai3()
        {
            Console.WriteLine("Bai 3 tuan 4");
            Tuan3 tuan3 = new Tuan3();
            tuan3.ReadMatrix2(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan4bai3.txt");
            Console.WriteLine(tuan3.ToString());
            Console.WriteLine(tuan3.CheckCutVertice(tuan3.u));

        }
        static void Tuan5Bai1()
        {
            Console.WriteLine("Bai 1 tuan 5");
            Tuan5 tuan5 = new Tuan5();
            tuan5.ReadMatrix2(@"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan5bai1 .txt");
            Console.WriteLine(tuan5.ToString());
            List<int> p = tuan5.DFS(tuan5.u);
            Console.WriteLine("So đinh {0}\n{1}", p.Count, string.Join(" ", p));

        }
        static void Tuan5Bai2()
        {
            Console.WriteLine("Bai 2 tuan 5");
            Tuan5 tuan5 = new Tuan5();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan5bai2.txt";

            tuan5.ReadMatrix3(path);
            Console.WriteLine(tuan5);

            tuan5.PathDFS(tuan5.u, tuan5.v);

        }
        static void Tuan6Bai1()
        {
            Console.WriteLine("Bai 1 tuan 6");
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan6bai1.txt";
            Tuan6 tuan6 = new Tuan6();
            tuan6.ReadMatrix(path);
            Console.WriteLine(tuan6);
            Console.WriteLine(tuan6.IsBipartite());
        }
        static void Tuan6Bai2()
        {
            Console.WriteLine("Bai 2 tuan 6");
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan6bai2.txt";
            Tuan6 tuan6 = new Tuan6();
            tuan6.ReadMatrix(path);
            Console.WriteLine(tuan6);
            Console.WriteLine(tuan6.IsCyclic());
        }
        static void Tuan6Bai3()
        {
            Console.WriteLine("Bai 3 tuan 6");
            Tuan6 tuan6 = new Tuan6();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan6bai3.txt";
            tuan6.ReadMatrix(path);
            Console.WriteLine(tuan6.ToString());
            tuan6.TopologicalSort();

        }
        static void Tuan7bai1()
        {
            Console.WriteLine("Bai 1 tuan 7");
            Tuan7 tuan7 = new Tuan7();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan7bai1.txt";

            tuan7.ReadMatrix4(path);
            Console.WriteLine(tuan7);

            Console.WriteLine(tuan7.u + " ... " + tuan7.v);
            tuan7.Dijkstra(tuan7.u, tuan7.v);

        }

        static void Tuan7bai2()
        {
            Console.WriteLine("Bai 2 tuan 7");
            Tuan7 tuan7 = new Tuan7();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan7bai2.txt";
            tuan7.ReadMatrix5(path);
            Console.WriteLine(tuan7);

            tuan7.Cau2(tuan7.u, tuan7.v, tuan7.x);

        }
        static void Tuan8bai1()
        {
            Console.WriteLine("Bai 1 tuan 8");
            Tuan8 tuan8 = new Tuan8();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan8bai1.txt";

            tuan8.ReadMatrix(path);
            Console.WriteLine(tuan8.ToString());

            Console.WriteLine(tuan8.Dijkstra(tuan8.x - 1, tuan8.y - 1));

        }
        static void Tuan8bai4()
        {
            Console.WriteLine("Bai 4 tuan 8");
            Tuan8 tuan8 = new Tuan8();
            string path = @"K:\Thuật toán đồ thị thực hành\thuattoandothii\thuattoandothii\Data\Tuan8bai2.txt";

            tuan8.Cau4(path);

        }
    }
}
