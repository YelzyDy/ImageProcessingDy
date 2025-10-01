using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageProcessing
{
    public static class ImageProcessor
    {
        public static Bitmap Copy(Bitmap src)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));
            return new Bitmap(src);
        }

        public static unsafe Bitmap Grayscale(Bitmap src)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));

            Bitmap result = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);

            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = result.LockBits(new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                byte* srcPtr = (byte*)srcData.Scan0;
                byte* dstPtr = (byte*)dstData.Scan0;

                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;

                for (int y = 0; y < src.Height; y++)
                {
                    byte* srcRow = srcPtr + (y * srcStride);
                    byte* dstRow = dstPtr + (y * dstStride);

                    for (int x = 0; x < src.Width; x++)
                    {
                        byte b = srcRow[x * 3];
                        byte g = srcRow[x * 3 + 1];
                        byte r = srcRow[x * 3 + 2];

                        byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);

                        dstRow[x * 3] = gray;
                        dstRow[x * 3 + 1] = gray;
                        dstRow[x * 3 + 2] = gray;
                    }
                }
            }
            finally
            {
                src.UnlockBits(srcData);
                result.UnlockBits(dstData);
            }

            return result;
        }

        public static unsafe Bitmap Invert(Bitmap src)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));

            Bitmap result = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);

            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = result.LockBits(new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                byte* srcPtr = (byte*)srcData.Scan0;
                byte* dstPtr = (byte*)dstData.Scan0;

                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;

                for (int y = 0; y < src.Height; y++)
                {
                    byte* srcRow = srcPtr + (y * srcStride);
                    byte* dstRow = dstPtr + (y * dstStride);

                    for (int x = 0; x < src.Width; x++)
                    {
                        dstRow[x * 3] = (byte)(255 - srcRow[x * 3]);
                        dstRow[x * 3 + 1] = (byte)(255 - srcRow[x * 3 + 1]);
                        dstRow[x * 3 + 2] = (byte)(255 - srcRow[x * 3 + 2]);
                    }
                }
            }
            finally
            {
                src.UnlockBits(srcData);
                result.UnlockBits(dstData);
            }

            return result;
        }

        public static unsafe Bitmap Sepia(Bitmap src)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));

            Bitmap result = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);

            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = result.LockBits(new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                byte* srcPtr = (byte*)srcData.Scan0;
                byte* dstPtr = (byte*)dstData.Scan0;

                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;

                for (int y = 0; y < src.Height; y++)
                {
                    byte* srcRow = srcPtr + (y * srcStride);
                    byte* dstRow = dstPtr + (y * dstStride);

                    for (int x = 0; x < src.Width; x++)
                    {
                        byte b = srcRow[x * 3];
                        byte g = srcRow[x * 3 + 1];
                        byte r = srcRow[x * 3 + 2];

                        int tr = (int)(0.393 * r + 0.769 * g + 0.189 * b);
                        int tg = (int)(0.349 * r + 0.686 * g + 0.168 * b);
                        int tb = (int)(0.272 * r + 0.534 * g + 0.131 * b);

                        dstRow[x * 3] = (byte)Math.Min(255, tb);
                        dstRow[x * 3 + 1] = (byte)Math.Min(255, tg);
                        dstRow[x * 3 + 2] = (byte)Math.Min(255, tr);
                    }
                }
            }
            finally
            {
                src.UnlockBits(srcData);
                result.UnlockBits(dstData);
            }

            return result;
        }

        public static Bitmap Histogram(Bitmap src)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));

            Bitmap gray = Grayscale(src);
            int[] histogram = new int[256];

            for (int y = 0; y < gray.Height; y++)
            {
                for (int x = 0; x < gray.Width; x++)
                {
                    int intensity = gray.GetPixel(x, y).R;
                    histogram[intensity]++;
                }
            }

            gray.Dispose();

            int histWidth = 512;
            int histHeight = 300;
            Bitmap histImage = new Bitmap(histWidth, histHeight);

            int maxValue = 0;
            foreach (int value in histogram)
            {
                if (value > maxValue)
                    maxValue = value;
            }

            if (maxValue == 0) return histImage;

            using (Graphics g = Graphics.FromImage(histImage))
            {
                g.Clear(Color.White);

                using (Pen gridPen = new Pen(Color.LightGray, 1))
                {
                    for (int i = 0; i < histWidth; i += 64)
                    {
                        g.DrawLine(gridPen, i, 0, i, histHeight);
                    }
                    for (int i = 0; i < histHeight; i += 50)
                    {
                        g.DrawLine(gridPen, 0, i, histWidth, i);
                    }
                }

                using (Brush histBrush = new SolidBrush(Color.Blue))
                {
                    float barWidth = (float)histWidth / 256f;

                    for (int i = 0; i < 256; i++)
                    {
                        int barHeight = (int)((histogram[i] / (float)maxValue) * (histHeight - 20));
                        float x = i * barWidth;

                        if (barHeight > 0)
                        {
                            g.FillRectangle(histBrush, x, histHeight - barHeight - 10,
                                Math.Max(1, barWidth - 1), barHeight);
                        }
                    }
                }

                using (Font labelFont = new Font("Arial", 8))
                using (Brush labelBrush = new SolidBrush(Color.Black))
                {
                    g.DrawString("0", labelFont, labelBrush, 2, histHeight - 15);
                    g.DrawString("255", labelFont, labelBrush, histWidth - 25, histHeight - 15);
                    g.DrawString("Pixel Intensity", labelFont, labelBrush, histWidth / 2 - 40, histHeight - 15);
                }
            }

            return histImage;
        }

        public static Bitmap SubtractImages(Bitmap imageA, Bitmap imageB, int threshold = 30)
        {
            if (imageA == null) throw new ArgumentNullException(nameof(imageA));
            if (imageB == null) throw new ArgumentNullException(nameof(imageB));

            if (imageA.Width != imageB.Width || imageA.Height != imageB.Height)
            {
                throw new ArgumentException("Images must have same dimensions.");
            }

            Bitmap result = new Bitmap(imageA.Width, imageA.Height);

            // Define the green screen color we want to remove
            Color greenScreen = Color.FromArgb(0, 255, 0);

            // Convert green screen color to grayscale for comparison
            int greenScreenGray = (greenScreen.R + greenScreen.G + greenScreen.B) / 3;

            for (int x = 0; x < imageA.Width; x++)
            {
                for (int y = 0; y < imageA.Height; y++)
                {
                    // Get pixel from Image A (the green screen image)
                    Color pixelA = imageA.GetPixel(x, y);

                    // Get pixel from Image B (the background image)
                    Color pixelB = imageB.GetPixel(x, y);

                    // Convert Image A pixel to grayscale
                    int grayA = (pixelA.R + pixelA.G + pixelA.B) / 3;

                    // Calculate the difference between Image A pixel and green screen
                    int difference = Math.Abs(grayA - greenScreenGray);

                    if (difference > threshold)
                    {
                        // Pixel is NOT green - keep the person from Image A
                        result.SetPixel(x, y, pixelA);
                    }
                    else
                    {
                        // Pixel IS green - replace with background from Image B
                        result.SetPixel(x, y, pixelB);
                    }
                }
            }

            return result;
        }
    }
}