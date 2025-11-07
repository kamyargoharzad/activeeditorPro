using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace activeeditorPro
{
    internal class g
    {

        public static void setg(Bitmap r, Byte value2 = 0, Byte va2 = 0)
        {
            for (int i = 0; i < r.Width; i++)
            {
                for (int j = 0; j < r.Height; j++)
                {
                    Color color = r.GetPixel(i, j);
                    byte red, green, blue;
                    if (color.R + va2 > 255)
                    {
                        red = 255;
                    }
                    else
                        red = Convert.ToByte(color.R + va2);
                    if (color.B + va2 > 255)
                    {
                        blue = 255;
                    }
                    else
                        blue = Convert.ToByte(color.B + va2);
                    if (color.G + value2 > 255)
                    {
                        green = 255;
                    }
                    else
                        green = Convert.ToByte(color.G + value2);

                    r.SetPixel(i, j, Color.FromArgb(red, green, blue));
                }
            }
        }
    }
}
