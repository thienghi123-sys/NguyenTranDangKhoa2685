using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thuattoandothii
{
    internal class DoDaiTrungBinh
    {
        // Định nghĩa một cạnh có trọng số (u, v, w)
        public class WeightedEdge
        {
            public int u, v, w;
            public WeightedEdge(int u, int v, int w)
            {
                this.u = u;
                this.v = v;
                this.w = w;
            }
        }
        public void GiaiBaiTap(string inputPath, string outputPath)
        {
            // 1. Kiểm tra file input
            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Khong tim thay file: " + inputPath);
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(inputPath);
                if (lines.Length == 0) return;
                // 2. Đọc N và M
                var firstLine = lines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int n = int.Parse(firstLine[0]);
                int m = int.Parse(firstLine[1]);

                List<WeightedEdge> edges = new List<WeightedEdge>();
                double totalWeight = 0; 
                int maxWeight = -1;     
                // 3. Đọc danh sách cạnh
                for (int i = 1; i <= m; i++)
                {
                    if (i >= lines.Length) break;
                    var parts = lines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 3)
                    {
                        int u = int.Parse(parts[0]);
                        int v = int.Parse(parts[1]);
                        int w = int.Parse(parts[2]);

                        edges.Add(new WeightedEdge(u, v, w));

                        totalWeight += w;
                        if (w > maxWeight) maxWeight = w;
                    }
                }

                // 4. Tính toán kết quả
                // a. Độ dài trung bình 
                double average = (m > 0) ? (totalWeight / m) : 0;
                // b. Tìm các cạnh có độ dài lớn nhất
                List<WeightedEdge> maxEdges = new List<WeightedEdge>();
                foreach (var edge in edges)
                {
                    if (edge.w == maxWeight)
                    {
                        maxEdges.Add(edge);
                    }
                }

                // 5. Ghi ra file Output
                if (File.Exists(outputPath)) File.Delete(outputPath);
                using (StreamWriter sw = new StreamWriter(outputPath))
                {
                    sw.WriteLine(average.ToString("0.00"));
                    sw.WriteLine(maxEdges.Count);
                    foreach (var edge in maxEdges)
                    {
                        sw.WriteLine($"{edge.u} {edge.v} {edge.w}");
                    }
                }
                Console.WriteLine(" Kiem tra file: " + outputPath);
                Console.WriteLine($"Trung binh: {average:0.00}");
                Console.WriteLine($"So canh lon nhat: {maxEdges.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi roi: " + ex.Message);
            }
        }
    }
}
