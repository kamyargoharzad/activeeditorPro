using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace activeeditorPro
{
    internal class b
    {
        public static void setb(Bitmap r, Byte value1 = 0, Byte va1 = 0)
        {
            for (int i = 0; i < r.Width; i++)
            {
                for (int j = 0; j < r.Height; j++)
                {
                    Color color = r.GetPixel(i, j);
                    byte red, green, blue;
                    if (color.R + va1 > 255)
                    {
                        red = 255;
                    }
                    else
                        red = Convert.ToByte(color.R +va1);
                    if (color.B + value1 > 255)
                    {
                        blue = 255;
                    }
                    else
                        blue = Convert.ToByte(color.B + value1);
                    if (color.G + va1 > 255)
                    {
                        green = 255;
                    }
                    else
                        green = Convert.ToByte(color.G + va1);

                    r.SetPixel(i, j, Color.FromArgb(red, green, blue));
                }
            }
        }
    }
}
