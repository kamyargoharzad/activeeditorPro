using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace activeeditorPro
{
    internal class na
    {
        public static bool naset(Bitmap b)
        {
            for (int i = 0; i < b.Width; i++)
            {
                for (int j = 0; j < b.Height; j++)
                {
                    Color color = b.GetPixel(i, j);
                    byte red = color.R;
                    byte green = color.G;
                    byte blue = color.B;
                    red = (byte)(255 - red);
                    green = (byte)(255 - green);
                    blue = (byte)(255 - blue);
                    
                    b.SetPixel(i, j, Color.FromArgb(red,green,blue));
                }



            }





            return true;
        }
    }
}
