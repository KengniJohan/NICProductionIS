using System.Drawing;
using System.IO;

namespace NICProductionIS.Utils
{
    public class Utils
    {
        public static byte[] ImageToByteArray(Image imageIn)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Save the image to the MemoryStream in its original format
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        public static  Image ByteArrayToImage(byte[] bytes)
        {
            Image returnImage = null;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                returnImage = Image.FromStream(ms);
            }

            return returnImage;
        }
    }
}
