using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace ImageProcessing
{
    public partial class Form1 : Form
    {
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private Bitmap currentFrame;
        private Bitmap imageA,imageB, colorGreen;
        private bool isCameraRunning = false;

        public Form1()
        {
            InitializeComponent();
            saveFileDialog1.Filter = "JPEG Image|*.jpg;*.jpeg|PNG Image|*.png|Bitmap Image|*.bmp|GIF Image|*.gif";
            saveFileDialog1.Title = "Save Image As";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                base.OnShown(e);
                this.Size = new Size(1025, 370);
                this.WindowState = FormWindowState.Normal;
                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (videoDevices.Count == 0)
                {
                    MessageBox.Show("No webcam devices found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cameraToolStripMenuItem.Enabled = false;
                    return;
                }

                videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoSource.NewFrame += new NewFrameEventHandler(videoSource_NewFrame);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Camera initialization error: {ex.Message}\nCamera features will be disabled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cameraToolStripMenuItem.Enabled = false;
            }
        }

        private void videoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            if (eventArgs?.Frame == null) return;

            try
            {
                Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

                if (pictureBox1.InvokeRequired)
                {
                    pictureBox1.Invoke(new Action<Bitmap>((f) =>
                    {
                        if (pictureBox1.Image != null)
                            pictureBox1.Image.Dispose();

                        UpdatePictureBox(pictureBox1, f);

                        if (currentFrame != null)
                            currentFrame.Dispose();
                        currentFrame = new Bitmap(f);
                    }), frame);
                }
                else
                {
                    if (pictureBox1.Image != null)
                        pictureBox1.Image.Dispose();

                    UpdatePictureBox(pictureBox1, frame);

                    if (currentFrame != null)
                        currentFrame.Dispose();
                    currentFrame = new Bitmap(frame);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Camera frame error: {ex.Message}");
            }
        }


        private void UpdatePictureBox(PictureBox pictureBox, Bitmap image)
        {
            var oldImage = pictureBox.Image;
            pictureBox.Image = image;
            oldImage?.Dispose();
        }

        private void onToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (videoSource != null && !isCameraRunning)
            {
                try
                {
                    videoSource.Start();
                    isCameraRunning = true;
                    onToolStripMenuItem.Enabled = false;
                    offToolStripMenuItem.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error starting camera: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void offToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (videoSource != null && isCameraRunning)
            {
                try
                {
                    videoSource.SignalToStop();
                    videoSource.WaitForStop();
                    isCameraRunning = false;
                    onToolStripMenuItem.Enabled = true;
                    offToolStripMenuItem.Enabled = false;
                    pictureBox1.Image = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error stopping camera: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFrame?.Dispose();
                    var image = new Bitmap(openFileDialog1.FileName);
                    UpdatePictureBox(pictureBox1, image); 
                    UpdatePictureBox(pictureBox2, new Bitmap(image)); 
                    currentFrame = new Bitmap(image);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    imageA?.Dispose(); 
                    imageA = new Bitmap(openFileDialog1.FileName);
                    UpdatePictureBox(pictureBox1, new Bitmap(imageA)); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading Image A: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoadBackground_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    imageB?.Dispose(); 
                    imageB = new Bitmap(openFileDialog2.FileName);
                    UpdatePictureBox(pictureBox2, new Bitmap(imageB));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading Image B: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (imageA == null || imageB == null)
            {
                MessageBox.Show("Please load both Image A (Green Screen) and Image B (Background) first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                colorGreen?.Dispose();
                colorGreen = new Bitmap(imageA.Width, imageA.Height);

                Bitmap back = new Bitmap(imageB, imageA.Size);

                Color green = Color.FromArgb(0, 255, 0);
                int greygreen = green.G;
                int threshold = 30;

                for (int x = 0; x < imageA.Width; x++)
                {
                    for (int y = 0; y < imageA.Height; y++)
                    {
                        Color pixel = imageA.GetPixel(x, y);
                        Color backPixel = back.GetPixel(x, y);

                        int diff = Math.Abs(pixel.G - greygreen);

                        if (diff <= threshold)
                            colorGreen.SetPixel(x, y, backPixel);
                        else
                            colorGreen.SetPixel(x, y, pixel);
                    }
                }

                UpdatePictureBox(pictureBox3, colorGreen);

                MessageBox.Show("Green screen removal complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during green screen removal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // basically a copy function from pictureBox1 to pictureBox2
        private void btnCaptureFrame_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null && isCameraRunning)
            {
                try
                {
                    var capturedFrame = new Bitmap(pictureBox1.Image);
                    UpdatePictureBox(pictureBox2, capturedFrame);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error capturing frame: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (pictureBox1.Image != null)
            {
                try
                {
                    // if naay image in PictureBox1 but camera isn't running, still copy it
                    var capturedFrame = new Bitmap(pictureBox1.Image);
                    UpdatePictureBox(pictureBox2, capturedFrame);
                    MessageBox.Show("Image copied to processing area! You can now apply filters.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error copying image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("No image available to capture. Please start camera or load an image first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void grayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyFilterToCurrentFrame(ImageProcessor.Grayscale);
        }

        private void invertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyFilterToCurrentFrame(ImageProcessor.Invert);
        }

        private void sepiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyFilterToCurrentFrame(ImageProcessor.Sepia);
        }

        private void showHistogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyFilterToCurrentFrame(ImageProcessor.Histogram);
        }

        private void ApplyFilterToCurrentFrame(Func<Bitmap, Bitmap> filter)
        {
            try
            {
                // no image in pictureBox2, auto-capture from currentFrame or live preview
                if (pictureBox2.Image == null)
                {
                    if (currentFrame != null)
                    {
                        var captureCopy = new Bitmap(currentFrame);
                        UpdatePictureBox(pictureBox2, captureCopy);
                    }
                    else if (pictureBox1.Image != null)
                    {
                        var liveCopy = new Bitmap(pictureBox1.Image);
                        UpdatePictureBox(pictureBox2, liveCopy);
                        currentFrame = new Bitmap(liveCopy);
                    }
                    else
                    {
                        MessageBox.Show("No image available to apply filter. Please start camera or load an image first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                var sourceImage = new Bitmap(pictureBox2.Image);
                var filteredImage = filter(sourceImage);
                UpdatePictureBox(pictureBox2, filteredImage);
                sourceImage.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying filter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var extension = System.IO.Path.GetExtension(saveFileDialog1.FileName).ToLower();
                        System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                        switch (extension)
                        {
                            case ".bmp":
                                format = System.Drawing.Imaging.ImageFormat.Bmp;
                                break;
                            case ".jpg":
                            case ".jpeg":
                                format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                break;
                            case ".gif":
                                format = System.Drawing.Imaging.ImageFormat.Gif;
                                break;
                            case ".png":
                                format = System.Drawing.Imaging.ImageFormat.Png;
                                break;
                            default:
                                MessageBox.Show("Unsupported file extension. Defaulting to PNG.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                        }

                        pictureBox2.Image.Save(saveFileDialog1.FileName, format);
                        MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void timer1_Tick(object sender, EventArgs e) { }

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            if (pictureBox3.Image != null)
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "JPEG Image|*.jpg;*.jpeg|PNG Image|*.png|Bitmap Image|*.bmp|GIF Image|*.gif";
                    saveDialog.Title = "Save Green Screen Result";
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            var extension = System.IO.Path.GetExtension(saveDialog.FileName).ToLower();
                            System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                            switch (extension)
                            {
                                case ".bmp": format = System.Drawing.Imaging.ImageFormat.Bmp; break;
                                case ".jpg":
                                case ".jpeg": format = System.Drawing.Imaging.ImageFormat.Jpeg; break;
                                case ".gif": format = System.Drawing.Imaging.ImageFormat.Gif; break;
                                case ".png": format = System.Drawing.Imaging.ImageFormat.Png; break;
                            }
                            pictureBox3.Image.Save(saveDialog.FileName, format);
                            MessageBox.Show("Result image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error saving result image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No result image to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && isCameraRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }

            imageA?.Dispose();
            imageB?.Dispose();
            currentFrame?.Dispose();
        }

        //DPI
        private void btnSmooth_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap src = new Bitmap(pictureBox2.Image);
                ConvMatrix.Smooth(src, 1); 
                pictureBox2.Image = src;
                
            }
            else
            {
                MessageBox.Show("No image loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSharpen_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap src = new Bitmap(pictureBox2.Image);
                ConvMatrix.Sharpen(src, 11); 
                pictureBox2.Image = src;
                
            }
            else
            {
                MessageBox.Show("No image loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGaussianBlur_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap src = new Bitmap(pictureBox2.Image);
                ConvMatrix.GaussianBlur(src, 4);
                pictureBox2.Image = src;
                
            }
            else
            {
                MessageBox.Show("No image loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMeanRemoval_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap src = new Bitmap(pictureBox2.Image);
                ConvMatrix.MeanRemoval(src, 9); 
                pictureBox2.Image = src;
            
            }
            else
            {
                MessageBox.Show("No image loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmboss_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap src = new Bitmap(pictureBox2.Image);
                ConvMatrix.Emboss(src, 4);
                pictureBox2.Image = src;
            }
            else
            {
                MessageBox.Show("No image loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}