using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursSapt8AI
{
    public class Vertex
    {
        public static Random random = new Random();
        public static int maxX = 800;
        public static int maxY = 600;

        public int id;
        public string name;
        public PointF location;
        public int size;
        public Color fillColor;

        public Vertex(Vertex clone)
        {
            this.id = clone.id;
            this.name = clone.name;
            this.size = clone.size;
            this.fillColor = clone.fillColor;
            float x = random.Next(maxX), y = random.Next(maxY);
            this.location = new PointF(x, y);   
        }

        public Vertex(int id, string data)
        {
            this.id = id;
            string[] local = data.Split([' '], 
                StringSplitOptions.RemoveEmptyEntries);
            name = local[0];
            location = new PointF(float.Parse(local[1]), float.Parse(local[2]));
            size = int.Parse(local[3]);
            fillColor = ColorTranslator.FromHtml(local[4]);
        }

        public void Draw(Graphics handler)
        {
            handler.FillEllipse(new SolidBrush(fillColor), location.X - size, location.Y - size, 2 * size, 2 * size);
            handler.DrawEllipse(Pens.Black, location.X - size, location.Y - size, 2 * size, 2 * size);
            handler.DrawString(name, new Font("Arial", 10, FontStyle.Regular), Brushes.Red, location);
        }
    }
}
