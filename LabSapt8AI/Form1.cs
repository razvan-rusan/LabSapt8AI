using CursSapt8AI;
using System.Windows.Forms;

namespace LabSapt8AI
{
    public partial class Form1 : Form
    {
        Graphics g;
        Bitmap b;
        Graph sablon;

        public Form1()
        {
            InitializeComponent();
            b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(b);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            sablon = new Graph(@"../../../DateIn.txt");
            sablon.Draw(g);

            Graph p1 = new Graph(sablon);
            p1.Draw(g);

            Graph p2 = new Graph(sablon);
            p2.Draw(g);

            listBox1.Items.Add(sablon.fadec().ToString("0.000"));
            listBox1.Items.Add(p1.fadec().ToString("0.000"));
            listBox1.Items.Add(p2.fadec().ToString("0.000"));
            pictureBox1.Image = b;
        }
    }
}
