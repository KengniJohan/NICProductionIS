using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace NICProductionIS.Utils
{
    public class Utils
    {
        public static byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Save the image to the MemoryStream in its original format
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        public static System.Drawing.Image ByteArrayToImage(byte[] bytes)
        {
            System.Drawing.Image returnImage = null;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                returnImage = System.Drawing.Image.FromStream(ms);
            }

            return returnImage;
        }
    }
}
