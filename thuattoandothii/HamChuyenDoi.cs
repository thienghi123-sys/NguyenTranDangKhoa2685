using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class HamChuyenDoi
    {
        public static AdjacencyList ConvertEdgListToAdjList(EdgeList edgeList)
        {
            AdjacencyList adjList = new AdjacencyList(edgeList.n);
            foreach (var edge in edgeList.edges)
            {
                int u = edge.Item1;
                int v = edge.Item2;
                adjList.list[u].AddLast(v); // Thêm v vào danh sách kề của u
                adjList.list[v].AddLast(u);// Thêm u vào danh sách kề của v (đồ thị vô hướng)
            }

            return adjList;
        }
        public static EdgeList ConvertAdjListToEdgList(AdjacencyList adjList)
        {
            EdgeList edgeList = new EdgeList(adjList.n);
            for (int i = 1; i < adjList.n; i++) 
            {
                foreach (var neighbor in adjList.list[i]) 
                {
                    if (neighbor > (i))
                    {
                        edgeList.edges.Add(new Tuple<int, int>(i, neighbor));
                    }
                }
            }
            return edgeList;
        }
        //Tạo đồ thị chuyển vị
        public static AdjacencyList TransposeGraph(AdjacencyList graph)
        {
            AdjacencyList transposedGraph = new AdjacencyList(graph.n);
            for (int u = 1; u <= graph.n; u++)
            {
                foreach (var v in graph.list[u])
                {
                    // Đảo hướng cạnh: (u, v) -> (v, u)
                    transposedGraph.list[v].AddLast(u);
                }
            }
            return transposedGraph;
        }
    }
}
