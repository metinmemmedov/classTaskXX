using System.Drawing.Imaging;
using System.Windows.Forms;

namespace classTaskXX
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point p;
        Pen pen;
        Pen eraser = new Pen(Color.White, 3);
        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(workplace.Width, workplace.Height);
            g = Graphics.FromImage(bmp);
            workplace.Image = bmp;
            pen = new Pen(Color.Black, 3);


            workplace.MouseDown += (s, e) => p = e.Location;
            workplace.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    g.DrawLine(pen, p, e.Location);
                    p = e.Location;
                    workplace.Refresh();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    g.DrawLine(eraser, p, e.Location);
                    p = e.Location;
                    workplace.Refresh();
                }
            };
            trackBar1.Scroll += (s, e) =>
            {
                pen.Width = trackBar1.Value;
                eraser.Width = trackBar1.Value;
                label1.Text = $"Thickness: {trackBar1.Value}";
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void workplace_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    //this.BackColor = colorDialog.Color; bu forma reng verir
                    pen.Color = colorDialog.Color; // bu menu reng verir
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            workplace.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG image|*.png|JPEG image|*.jpg|";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if(saveFileDialog.FilterIndex == 1)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(saveFileDialog.FileName, format);
                MessageBox.Show("Image successfully saved.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
