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

            Color greenScreen = Color.FromArgb(0, 255, 0);

            int greenScreenGray = (greenScreen.R + greenScreen.G + greenScreen.B) / 3;

            for (int x = 0; x < imageA.Width; x++)
            {
                for (int y = 0; y < imageA.Height; y++)
                {
                    Color pixelA = imageA.GetPixel(x, y);
                    Color pixelB = imageB.GetPixel(x, y);
                    int grayA = (pixelA.R + pixelA.G + pixelA.B) / 3;
                    int difference = Math.Abs(grayA - greenScreenGray);

                    if (difference > threshold)
                    {
                        // pixel is NOT green: keep the person from Image A
                        result.SetPixel(x, y, pixelA);
                    }
                    else
                    {
                        result.SetPixel(x, y, pixelB);
                    }
                }
            }

            return result;
        }
    }

    //DIP
    public class ConvMatrix
    {
        public int TopLeft = 0, TopMid = 0, TopRight = 0;
        public int MidLeft = 0, Pixel = 1, MidRight = 0;
        public int BottomLeft = 0, BottomMid = 0, BottomRight = 0;
        public int Factor = 1;
        public int Offset = 0;
        public void SetAll(int nVal)
        {
            TopLeft = TopMid = TopRight = MidLeft = Pixel = MidRight =
            BottomLeft = BottomMid = BottomRight = nVal;
        }

        public static bool Conv3x3(Bitmap b, ConvMatrix m)
        {
            if (m.Factor == 0) return false;
            Bitmap bSrc = (Bitmap)b.Clone();
            BitmapData bmData = b.LockBits(new Rectangle(0, 0, b.Width, b.Height),
                                ImageLockMode.ReadWrite,
                                PixelFormat.Format24bppRgb);
            BitmapData bmSrc = bSrc.LockBits(new Rectangle(0, 0, bSrc.Width, bSrc.Height),
                               ImageLockMode.ReadWrite,
                               PixelFormat.Format24bppRgb);
            int stride = bmData.Stride;
            int stride2 = stride * 2;
            System.IntPtr Scan0 = bmData.Scan0;
            System.IntPtr SrcScan0 = bmSrc.Scan0;

            unsafe
            {
                byte* p = (byte*)(void*)Scan0;
                byte* pSrc = (byte*)(void*)SrcScan0;
                int nOffset = stride - b.Width * 3;
                int nWidth = b.Width - 2;
                int nHeight = b.Height - 2;
                int nPixel;

                for (int y = 0; y < nHeight; ++y)
                {
                    for (int x = 0; x < nWidth; ++x)
                    {
                        // Blue channel
                        nPixel = (((pSrc[2] * m.TopLeft) +
                                (pSrc[5] * m.TopMid) +
                                (pSrc[8] * m.TopRight) +
                                (pSrc[2 + stride] * m.MidLeft) +
                                (pSrc[5 + stride] * m.Pixel) +
                                (pSrc[8 + stride] * m.MidRight) +
                                (pSrc[2 + stride2] * m.BottomLeft) +
                                (pSrc[5 + stride2] * m.BottomMid) +
                                (pSrc[8 + stride2] * m.BottomRight)) / m.Factor) + m.Offset;
                        if (nPixel < 0) nPixel = 0;
                        if (nPixel > 255) nPixel = 255;
                        p[5 + stride] = (byte)nPixel;

                        // Green channel
                        nPixel = (((pSrc[1] * m.TopLeft) +
                                (pSrc[4] * m.TopMid) +
                                (pSrc[7] * m.TopRight) +
                                (pSrc[1 + stride] * m.MidLeft) +
                                (pSrc[4 + stride] * m.Pixel) +
                                (pSrc[7 + stride] * m.MidRight) +
                                (pSrc[1 + stride2] * m.BottomLeft) +
                                (pSrc[4 + stride2] * m.BottomMid) +
                                (pSrc[7 + stride2] * m.BottomRight)) / m.Factor) + m.Offset;
                        if (nPixel < 0) nPixel = 0;
                        if (nPixel > 255) nPixel = 255;
                        p[4 + stride] = (byte)nPixel;

                        // Red channel
                        nPixel = (((pSrc[0] * m.TopLeft) +
                                (pSrc[3] * m.TopMid) +
                                (pSrc[6] * m.TopRight) +
                                (pSrc[0 + stride] * m.MidLeft) +
                                (pSrc[3 + stride] * m.Pixel) +
                                (pSrc[6 + stride] * m.MidRight) +
                                (pSrc[0 + stride2] * m.BottomLeft) +
                                (pSrc[3 + stride2] * m.BottomMid) +
                                (pSrc[6 + stride2] * m.BottomRight)) / m.Factor) + m.Offset;
                        if (nPixel < 0) nPixel = 0;
                        if (nPixel > 255) nPixel = 255;
                        p[3 + stride] = (byte)nPixel;

                        p += 3;
                        pSrc += 3;
                    }
                    p += nOffset;
                    pSrc += nOffset;
                }
            }
            b.UnlockBits(bmData);
            bSrc.UnlockBits(bmSrc);
            return true;
        }

        public static bool Smooth(Bitmap b, int nWeight /* default to 1 */)
        {
            ConvMatrix m = new ConvMatrix();
            m.SetAll(1);
            m.Pixel = nWeight;
            m.Factor = nWeight + 8;
            return ConvMatrix.Conv3x3(b, m);
        }


        public static bool GaussianBlur(Bitmap b, int nWeight)
        {
            ConvMatrix m = new ConvMatrix();
            m.TopLeft = 1; m.TopMid = 2; m.TopRight = 1;
            m.MidLeft = 2; m.Pixel = nWeight; m.MidRight = 2;
            m.BottomLeft = 1; m.BottomMid = 2; m.BottomRight = 1;
            m.Factor = nWeight + 12;
            return ConvMatrix.Conv3x3(b, m);
        }

        public static bool Sharpen(Bitmap b, int nWeight)
        {
            ConvMatrix m = new ConvMatrix();
            m.TopLeft = 0; m.TopMid = -2; m.TopRight = 0;
            m.MidLeft = -2; m.Pixel = nWeight; m.MidRight = -2;
            m.BottomLeft = 0; m.BottomMid = -2; m.BottomRight = 0;
            m.Factor = nWeight - 8;
            return ConvMatrix.Conv3x3(b, m);
        }

        public static bool MeanRemoval(Bitmap b, int nWeight)
        {
            ConvMatrix m = new ConvMatrix();
            m.TopLeft = -1; m.TopMid = -1; m.TopRight = -1;
            m.MidLeft = -1; m.Pixel = nWeight; m.MidRight = -1;
            m.BottomLeft = -1; m.BottomMid = -1; m.BottomRight = -1;
            m.Factor = nWeight - 8;
            return ConvMatrix.Conv3x3(b, m);
        }

        public static bool Emboss(Bitmap b, int nWeight)
        {
            ConvMatrix m = new ConvMatrix();
            m.TopLeft = -1; m.TopMid = 0; m.TopRight = -1;
            m.MidLeft = 0; m.Pixel = nWeight; m.MidRight = 0;
            m.BottomLeft = -1; m.BottomMid = 0; m.BottomRight = -1;
            m.Factor = 1;
            m.Offset = 127;
            return ConvMatrix.Conv3x3(b, m);
        }

    }

}

