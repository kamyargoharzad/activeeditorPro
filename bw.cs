using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace activeeditorPro
{
    internal class bw
    {
        public static bool bwset(Bitmap b )
        {
            for ( int i = 0; i < b.Width; i++ ) 
            {
                for (int j = 0; j < b.Height; j++)
                {
                    Color color = b.GetPixel( i, j );
                    byte red = color.R;
                    byte green = color.G;
                    byte blue = color.B;
                    byte gray = (byte)((red + green + blue) / 3);
                    b.SetPixel(i, j, Color.FromArgb(gray,gray,gray));
                }



            }
            
            
            
            
            
            return true;
        }
    }
}


