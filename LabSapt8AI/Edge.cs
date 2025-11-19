using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt8AI
{
    public class Edge
    {
        public Vertex a, b;
        public float pound;

        public Edge(string data, List<Vertex> vertices)
        {
            string[] local = data.Split(new char[] { ' ' }, 
                StringSplitOptions.RemoveEmptyEntries);
            a = vertices[(int.Parse(local[0]))];
            b = vertices[(int.Parse(local[1]))];
            pound = float.Parse(local[2]);
        }

        public Edge(Vertex a, Vertex b, float pound) {
            this.a = a;
            this.b = b;
            this.pound = pound;
        }

        public void Draw(Graphics handler)
        {
            handler.DrawLine(Pens.Black, a.location, b.location);
            PointF mid = new PointF((a.location.X + b.location.X) / 2,
                (a.location.Y + b.location.Y) / 2);
            handler.DrawString(pound.ToString(), new Font("Arial", 8, 
                FontStyle.Bold), Brushes.Blue, mid);
        }

        
    }
}
