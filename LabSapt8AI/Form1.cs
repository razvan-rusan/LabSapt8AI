using CursSapt8AI;
using System.Windows.Forms;

namespace LabSapt8AI
{
    public partial class Form1 : Form
    {
        Graphics g;
        Bitmap b;
        Graph demo;

        public Form1()
        {
            InitializeComponent();
            b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(b);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            demo = new Graph(@"../../../DateIn.txt");
            demo.Draw(g);
            listBox1.Items.Add(demo.fadec().ToString("0.000"));
            pictureBox1.Image = b;
        }
    }
}
