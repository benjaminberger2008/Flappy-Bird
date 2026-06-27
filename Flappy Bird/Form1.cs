using System.DirectoryServices.ActiveDirectory;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;

namespace Flappy_Bird
{
    public partial class Form1 : Form
    {
        private const int gravity = 2;
        private const int jumpStrength = -15;
        private double speedY;
        private int y;
        private Random rng;
        private bool isRunning = false;
        public Form1()
        {
            InitializeComponent();
            speedY = jumpStrength;
            y = bird.Location.Y;
            Image i = pipeTop.Image;
            i.RotateFlip(RotateFlipType.Rotate180FlipX);
            pipeTop.Image = i;
            rng = new Random();
            ResetPipes();
            this.Width = 325;
            this.Height = 550;
            bird.Parent = background;
            grass.Parent = background;
            pipeTop.Parent = background;
            pipeBottom.Parent = background;
            deathMessage.Visible = false;
            deathMessage.Parent = background;
        }
        private async void GameLoop()
        {
            while (true)
            {
                MovePipes(3);
                speedY += gravity;
                if (speedY > 25) speedY = 25;
                y += (int)speedY;
                if (y < 0 || y > grass.Top - bird.Height || IsTouching(bird, pipeBottom) || IsTouching(bird, pipeTop)) break;
                bird.Top = y;
                await Task.Delay(20);
            }
            deathMessage.Visible = true;
        }
        private void MovePipes(int speed)
        {
            pipeTop.Left -= speed;
            pipeBottom.Left -= speed;
            if (pipeTop.Left < 0 - pipeTop.Width)
            {
                ResetPipes();
            }
        }
        private void ResetPipes()
        {
            pipeTop.Left = this.Width;
            pipeBottom.Left = this.Width;
            pipeTop.Top = -(rng.Next(180) - 50);
            pipeBottom.Top = pipeTop.Top + 450;
        }
        private bool IsTouching(PictureBox pictureBox1, PictureBox pictureBox2)
        {
            if (pictureBox1.Location.X + pictureBox1.Width < pictureBox2.Location.X) return false;
            if (pictureBox2.Location.X + pictureBox2.Width < pictureBox1.Location.X) return false;
            if (pictureBox1.Location.Y + pictureBox1.Height < pictureBox2.Location.Y) return false;
            if (pictureBox2.Location.Y + pictureBox2.Height < pictureBox1.Location.Y) return false;
            return true;
        }
        private void bird_Click(object sender, EventArgs e)
        {
        if (!isRunning)
            {
                isRunning = true;
                GameLoop();
            }
        }
        private void background_Click(object sender, EventArgs e)
        {
            speedY = jumpStrength;
        }
    }
}
