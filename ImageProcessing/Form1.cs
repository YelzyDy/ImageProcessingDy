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
        private Bitmap imageA;
        private Bitmap imageB;
        private bool isCameraRunning = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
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
                        UpdatePictureBox(pictureBox1, f);
                        currentFrame = new Bitmap(f); // Update current frame for processing
                    }), frame);
                }
                else
                {
                    UpdatePictureBox(pictureBox1, frame);
                    currentFrame = new Bitmap(frame); // Update current frame for processing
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

        // Menu: Load image for processing
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFrame?.Dispose();
                    var image = new Bitmap(openFileDialog1.FileName);
                    UpdatePictureBox(pictureBox1, image); // Show in left box
                    UpdatePictureBox(pictureBox2, new Bitmap(image)); // Also copy to middle box for processing
                    currentFrame = new Bitmap(image);
                    MessageBox.Show("Image loaded! You can now apply filters.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Button: Load Image A (the GREEN SCREEN image)
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    imageA?.Dispose(); // This is Image A (green screen)
                    imageA = new Bitmap(openFileDialog1.FileName);
                    UpdatePictureBox(pictureBox1, new Bitmap(imageA)); // Show in LEFT box
                    MessageBox.Show("Image A (Green Screen) loaded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading Image A: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Button: Load Image B (the ORDINARY background image)
        private void btnLoadBackground_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    imageB?.Dispose(); // This is Image B (background)
                    imageB = new Bitmap(openFileDialog2.FileName);
                    UpdatePictureBox(pictureBox2, new Bitmap(imageB)); // Show in MIDDLE box
                    MessageBox.Show("Image B (Background) loaded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading Image B: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Button: Perform subtraction
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (imageA == null || imageB == null)
            {
                MessageBox.Show("Please load both Image A (Green Screen) and Image B (Background) first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Bitmap result = ImageProcessor.SubtractImages(imageA, imageB, 30);
                UpdatePictureBox(pictureBox3, result); // Show result in RIGHT box
                MessageBox.Show("Green screen removal complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during green screen removal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Menu: Load image for processing (camera/input workflow)
        //private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    if (openFileDialog1.ShowDialog() == DialogResult.OK)
        //    {
        //        try
        //        {
        //            currentFrame?.Dispose();
        //            var image = new Bitmap(openFileDialog1.FileName);
        //            UpdatePictureBox(pictureBox1, image); // Show in left box for processing
        //            currentFrame = new Bitmap(image);
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}

        // Capture frame from camera for processing
        private void btnCaptureFrame_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null && isCameraRunning)
            {
                try
                {
                    // Capture the current frame from PictureBox1 and copy to PictureBox2
                    var capturedFrame = new Bitmap(pictureBox1.Image);
                    UpdatePictureBox(pictureBox2, capturedFrame);
                    MessageBox.Show("Frame captured! You can now apply filters.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    // If there's an image in PictureBox1 but camera isn't running, still copy it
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

        // Image processing filters (apply to pictureBox2)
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
            // Use pictureBox2 as source for filters
            if (pictureBox2.Image != null)
            {
                try
                {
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
            else
            {
                MessageBox.Show("No image available to apply filter. Please load or capture an image first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        pictureBox2.Image.Save(saveFileDialog1.FileName);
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
    }
}