
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mandelbrot_Set
{
    public partial class Form1 : Form
    {

        double Xmin = -2.5, Xmax = 1.0, Ymin = -0.962, Ymax = 0.962;
        int zoomLevel = 0;

        public Form1() { InitializeComponent(); }

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap pic = Mandelbrotset(picMandel, Xmax, Xmin, Ymax, Ymin);
            picMandel.Image = pic;
        }

        static Bitmap Mandelbrotset(PictureBox picMandel, double Xmin, double Xmax,
                                    double Ymin, double Ymax)
        {
            Bitmap pic = new Bitmap(picMandel.Width, picMandel.Height);

            double zx = 0;
            double zy = 0;
            double cx = 0;
            double cy = 0;

            double xzoom = ((Xmax - Xmin) / Convert.ToDouble(pic.Width));
            double yzoom = ((Ymax - Ymin) / Convert.ToDouble(pic.Height));
            double tempzx = 0;

            int loopgo = 0; // this is the "fate counter"
            for (int x = 0; x < pic.Width; x++)
            {
                cx = (xzoom * x) + Xmin;
                for (int y = 0; y < pic.Height; y++)
                {
                    zx = 0;
                    zy = 0;
                    cy = Ymax - (yzoom * y);
                    loopgo = 0;

                    while (zx * zx + zy * zy <= 4 && loopgo < 1000)
                    {
                        loopgo++;
                        tempzx = zx;
                        zx = (zx * zx) - (zy * zy) + cx;
                        zy = (2 * tempzx * zy) + cy;
                    }
                    if (loopgo != 1000)
                    {
                        pic.SetPixel(x, y,
                                     Color.FromArgb(loopgo % 128 * 2, loopgo % 32 * 7,
                                                    loopgo % 16 * 14));
                    }
                    else
                    {
                        pic.SetPixel(x, y, Color.Black);
                    }
                }
            }
            return pic;
        }

        private void picMandel_MouseClick(object sender, MouseEventArgs e) { }

        private void picMandel_MouseMove(object sender, MouseEventArgs e) { }

        private void Form1_KeyDown(object sender, KeyEventArgs e) { }

        private void btnHelp_Click(object sender, EventArgs e) { }

        private void btnDestStep_Click(object sender, EventArgs e) { }

        private void tmrDestStep_Tick(object sender, EventArgs e) { }

        private void tmrHover_Tick(object sender, EventArgs e) { }
    }
}
