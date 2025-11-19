using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using LabSapt8AI;

namespace CursSapt8AI
{
    public class Graph
    {
        public List<Vertex> vertices;
        List<Edge> edges;
        static bool[,] mA; //matrice adiacenta
        
    // pentru ca clonele raman cu aceeasi matrice de adiacenta
        

        public Graph(Graph clone)
        {
            this.vertices = new List<Vertex>();
            this.edges = new List<Edge>();
            for (int i = 0; i < clone.vertices.Count; i++)
            {
                this.vertices.Add(new Vertex(clone.vertices[i]));
            }
            foreach (Edge edge in clone.edges)
            {
                this.edges.Add(
                    new Edge(
                        this.vertices[edge.a.id], 
                        this.vertices[edge.b.id], 
                        edge.pound
                        )
                    );
            }
            //mA = new bool[clone.vertices.Count, clone.vertices.Count];
        }
        public Graph(string filename)
        {
            vertices = [];
            edges = [];

            TextReader load = new StreamReader(filename);

            int n = int.Parse(load.ReadLine());
            mA = new bool[n, n];
            for (int i = 0; i < n; i++)
            {
                vertices.Add(new Vertex(i, load.ReadLine()));
            }
            string buffer;
            while ((buffer = load.ReadLine()) != null)
            {
                string[] local = buffer.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                Vertex x = vertices[int.Parse(local[0])];
                Vertex y = vertices[int.Parse(local[1])];
                float pound = float.Parse(local[2]);
                edges.Add(new Edge(x, y, pound));
                mA[x.id, y.id] = true;
                mA[y.id, x.id] = true;
                //edges.Add(new Edge(buffer, vertices));
            }
        }
        public void Draw(Graphics handler)
        {
            foreach (Edge edge in edges)
            {
                edge.Draw(handler);
            }

            foreach (Vertex vertex in vertices)
            {
                vertex.Draw(handler);
            }
        }

        public double fadec()
        {
            double tor = 0;
            for (int i = 0; i < vertices.Count; i++)
            {
                for (int j = 0; j < vertices.Count; j++)
                {
                    if (mA[i,j])
                    {
                        double t = MyMath.DEuclid(vertices[i].location, vertices[j].location);
                        tor += t * t;
                    }
                }
            }
            return tor;
        }

    }
}

