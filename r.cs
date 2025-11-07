using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace activeeditorPro
{
    internal class r
    {
        public static void setr(Bitmap r,Byte value = 0,Byte va = 0)
        {
            for (int i = 0; i < r.Width; i++) 
            { 
               for (int j =0;j < r.Height; j++ )
                {
                    Color color = r.GetPixel(i,j);
                    byte red , green , blue ;
                    if (color.R + value > 255)
                    {
                        red = 255;
                    }
                    else
                        red = Convert.ToByte(color.R + value);
                    if (color.B + va > 255)
                    {
                        blue = 255;
                    }
                    else
                        blue = Convert.ToByte(color.B + va);
                    if (color.G + va > 255)
                    {
                        green = 255;
                    }
                    else
                        green = Convert.ToByte(color.G + va);

                    r.SetPixel(i, j, Color.FromArgb(red,green,blue));
                }
            }
        }
         
    }
}
