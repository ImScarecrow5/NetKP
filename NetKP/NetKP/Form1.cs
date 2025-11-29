using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NetKP
{
    public partial class Form1 : Form
    {
        private List<Point> nodes = new List<Point>();
        private List<Tuple<int, int>> edges = new List<Tuple<int, int>>();
        private int currentNode = -1;
        private int n;
        private int[,] A; 

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            this.MouseClick += Form1_MouseClick;
            this.Paint += Form1_Paint;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                if (Distance(nodes[i], e.Location) < 20)
                {
                    if (currentNode != -1 && currentNode != i)
                    {
                        var newEdge = new Tuple<int, int>(Math.Min(currentNode, i), Math.Max(currentNode, i));
                        if (!edges.Contains(newEdge))
                        {
                            edges.Add(newEdge);
                        }
                    }
                    currentNode = i;
                    Invalidate();
                    return;
                }
            }
            nodes.Add(e.Location);
            int newIndex = nodes.Count - 1;

            if (currentNode != -1)
            {
                var newEdge = new Tuple<int, int>(Math.Min(currentNode, newIndex), Math.Max(currentNode, newIndex));
                if (!edges.Contains(newEdge))
                {
                    edges.Add(newEdge);
                }
            }

            currentNode = newIndex;
            Invalidate();
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            foreach (var edge in edges)
            {
                g.DrawLine(Pens.Black, nodes[edge.Item1], nodes[edge.Item2]);
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                Rectangle r = new Rectangle(nodes[i].X - 10, nodes[i].Y - 10, 20, 20);
                Brush fill = (i == currentNode ? Brushes.Yellow : Brushes.LightBlue);
                g.FillEllipse(fill, r);
                g.DrawEllipse(Pens.Black, r);
                g.DrawString((i + 1).ToString(), this.Font, Brushes.Black, nodes[i].X - 4, nodes[i].Y - 8);
            }
        }

        private double Distance(Point a, Point b)
        {
            return Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            nodes.Clear();
            edges.Clear();
            currentNode = -1;
            Invalidate();
        }

        private void buttonShowEdges_Click(object sender, EventArgs e)
        {
            string message = "Ребра:\n";
            foreach (var edge in edges)
            {
                message += $"{edge.Item1 + 1} — {edge.Item2 + 1}\n";
            }
            MessageBox.Show(message, "Ребра");
        }

        private void buttonGamil_Click(object sender, EventArgs e)
        {
            n = nodes.Count;
            if (n == 0)
            {
                MessageBox.Show("Граф пустой.", "Ошибка");
                return;
            }

            A = new int[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    A[i, j] = 0;

            foreach (var edge in edges)
            {
                A[edge.Item1, edge.Item2] = 1;
                A[edge.Item2, edge.Item1] = 1;
            }

            bool pathFound = false;
            List<int> bestPath = null;

            for (int start = 0; start < n; start++)
            {
                bool[] visited = new bool[n];
                List<int> path = new List<int>();
                visited[start] = true;
                path.Add(start);

                if (HamiltonianSearch(path, visited))
                {
                    pathFound = true;
                    bestPath = new List<int>(path);
                    break;
                }
            }

            if (pathFound)
            {
                string res = "Гамильтонов путь:\n";
                for (int i = 0; i < bestPath.Count; i++)
                {
                    res += (bestPath[i] + 1).ToString();
                    if (i != bestPath.Count - 1)
                        res += " -> ";
                }
                MessageBox.Show(res, "Результат");
            }
            else
            {
                MessageBox.Show("Гамильтонов путь не найден.", "Результат");
            }
        }

        private bool HamiltonianSearch(List<int> currentPath, bool[] visited)
        {
            if (currentPath.Count == n)
            {
                return true; 
            }

            int last = currentPath[currentPath.Count - 1];

            for (int next = 0; next < n; next++)
            {
                if (A[last, next] == 1 && !visited[next])
                {
                    visited[next] = true;
                    currentPath.Add(next);
                    if (HamiltonianSearch(currentPath, visited))
                    {
                        return true;
                    }
                    currentPath.RemoveAt(currentPath.Count - 1);
                    visited[next] = false;
                }
            }

            return false;
        }
    }
}