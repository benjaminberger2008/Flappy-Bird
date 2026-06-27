namespace Flappy_Bird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            bird = new PictureBox();
            pipeBottom = new PictureBox();
            pipeTop = new PictureBox();
            grass = new PictureBox();
            background = new PictureBox();
            deathMessage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)bird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeBottom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grass).BeginInit();
            ((System.ComponentModel.ISupportInitialize)background).BeginInit();
            ((System.ComponentModel.ISupportInitialize)deathMessage).BeginInit();
            SuspendLayout();
            // 
            // bird
            // 
            bird.BackColor = Color.Transparent;
            bird.Image = Properties.Resources.yellowbird_midflap;
            bird.Location = new Point(72, 177);
            bird.Name = "bird";
            bird.Size = new Size(31, 25);
            bird.SizeMode = PictureBoxSizeMode.Zoom;
            bird.TabIndex = 0;
            bird.TabStop = false;
            bird.Click += bird_Click;
            // 
            // pipeBottom
            // 
            pipeBottom.BackColor = Color.Transparent;
            pipeBottom.Image = Properties.Resources.pipe_green;
            pipeBottom.Location = new Point(242, 220);
            pipeBottom.Name = "pipeBottom";
            pipeBottom.Size = new Size(55, 324);
            pipeBottom.SizeMode = PictureBoxSizeMode.Zoom;
            pipeBottom.TabIndex = 1;
            pipeBottom.TabStop = false;
            pipeBottom.Click += background_Click;
            // 
            // pipeTop
            // 
            pipeTop.BackColor = Color.Transparent;
            pipeTop.Image = Properties.Resources.pipe_green;
            pipeTop.Location = new Point(242, -176);
            pipeTop.Name = "pipeTop";
            pipeTop.Size = new Size(55, 324);
            pipeTop.SizeMode = PictureBoxSizeMode.Zoom;
            pipeTop.TabIndex = 2;
            pipeTop.TabStop = false;
            pipeTop.Click += background_Click;
            // 
            // grass
            // 
            grass.BackColor = Color.Transparent;
            grass.Image = Properties.Resources._base;
            grass.Location = new Point(45, 550);
            grass.Name = "grass";
            grass.Size = new Size(323, 109);
            grass.SizeMode = PictureBoxSizeMode.Zoom;
            grass.TabIndex = 3;
            grass.TabStop = false;
            // 
            // background
            // 
            background.Image = Properties.Resources.background_night;
            background.Location = new Point(-47, -95);
            background.Name = "background";
            background.Size = new Size(404, 608);
            background.SizeMode = PictureBoxSizeMode.Zoom;
            background.TabIndex = 4;
            background.TabStop = false;
            background.Click += background_Click;
            background.DoubleClick += background_Click;
            // 
            // deathMessage
            // 
            deathMessage.BackColor = Color.Transparent;
            deathMessage.Image = Properties.Resources.gameover;
            deathMessage.Location = new Point(99, 220);
            deathMessage.Name = "deathMessage";
            deathMessage.Size = new Size(198, 47);
            deathMessage.SizeMode = PictureBoxSizeMode.Zoom;
            deathMessage.TabIndex = 5;
            deathMessage.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(800, 450);
            Controls.Add(deathMessage);
            Controls.Add(grass);
            Controls.Add(bird);
            Controls.Add(pipeTop);
            Controls.Add(pipeBottom);
            Controls.Add(background);
            Name = "Form1";
            Text = "Flappy Bird";
            ((System.ComponentModel.ISupportInitialize)bird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeBottom).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)grass).EndInit();
            ((System.ComponentModel.ISupportInitialize)background).EndInit();
            ((System.ComponentModel.ISupportInitialize)deathMessage).EndInit();
            ResumeLayout(false);
        }

        private void Background_DoubleClick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox bird;
        private PictureBox pipeBottom;
        private PictureBox pipeTop;
        private PictureBox grass;
        private PictureBox background;
        private PictureBox deathMessage;
    }
}
