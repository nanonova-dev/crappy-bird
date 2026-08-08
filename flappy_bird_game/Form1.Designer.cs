namespace flappy_bird_game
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
            components = new System.ComponentModel.Container();
            pipetop = new PictureBox();
            crappy = new PictureBox();
            pipebottom = new PictureBox();
            ground = new PictureBox();
            Scorebox = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            gameovertext = new Label();
            ((System.ComponentModel.ISupportInitialize)pipetop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)crappy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipebottom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ground).BeginInit();
            SuspendLayout();
            // 
            // pipetop
            // 
            pipetop.Image = Properties.Resources.Untitled_design_removebg_preview;
            pipetop.Location = new Point(265, -6);
            pipetop.Name = "pipetop";
            pipetop.Size = new Size(115, 199);
            pipetop.SizeMode = PictureBoxSizeMode.StretchImage;
            pipetop.TabIndex = 0;
            pipetop.TabStop = false;
            pipetop.Click += pipetop_Click;
            // 
            // crappy
            // 
            crappy.BackColor = Color.Transparent;
            crappy.Image = Properties.Resources.crappy;
            crappy.Location = new Point(52, 262);
            crappy.Name = "crappy";
            crappy.Size = new Size(64, 48);
            crappy.SizeMode = PictureBoxSizeMode.StretchImage;
            crappy.TabIndex = 1;
            crappy.TabStop = false;
            // 
            // pipebottom
            // 
            pipebottom.Image = Properties.Resources.p;
            pipebottom.Location = new Point(306, 344);
            pipebottom.Name = "pipebottom";
            pipebottom.Size = new Size(115, 166);
            pipebottom.SizeMode = PictureBoxSizeMode.StretchImage;
            pipebottom.TabIndex = 2;
            pipebottom.TabStop = false;
            // 
            // ground
            // 
            ground.Image = Properties.Resources.ground;
            ground.Location = new Point(-23, 501);
            ground.Name = "ground";
            ground.Size = new Size(632, 67);
            ground.SizeMode = PictureBoxSizeMode.StretchImage;
            ground.TabIndex = 3;
            ground.TabStop = false;
            ground.Click += ground_Click;
            // 
            // Scorebox
            // 
            Scorebox.AutoSize = true;
            Scorebox.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Scorebox.Location = new Point(12, 9);
            Scorebox.Name = "Scorebox";
            Scorebox.Size = new Size(104, 27);
            Scorebox.TabIndex = 4;
            Scorebox.Text = "Score : 0";
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 20;
            gameTimer.Tick += gametimerEvent;
            // 
            // gameovertext
            // 
            gameovertext.AutoSize = true;
            gameovertext.BackColor = Color.Transparent;
            gameovertext.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gameovertext.ForeColor = Color.FromArgb(255, 128, 0);
            gameovertext.Location = new Point(265, 283);
            gameovertext.Name = "gameovertext";
            gameovertext.Size = new Size(0, 27);
            gameovertext.TabIndex = 5;
            gameovertext.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(584, 561);
            Controls.Add(gameovertext);
            Controls.Add(Scorebox);
            Controls.Add(crappy);
            Controls.Add(pipebottom);
            Controls.Add(ground);
            Controls.Add(pipetop);
            Name = "Form1";
            Text = "crappy bird";
            Load += Form1_Load;
            KeyDown += gameKeyDown;
            KeyUp += gameKeyup;
            ((System.ComponentModel.ISupportInitialize)pipetop).EndInit();
            ((System.ComponentModel.ISupportInitialize)crappy).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipebottom).EndInit();
            ((System.ComponentModel.ISupportInitialize)ground).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pipetop;
        private PictureBox crappy;
        private PictureBox pipebottom;
        private PictureBox ground;
        private Label Scorebox;
        private System.Windows.Forms.Timer gameTimer;
        private Label gameovertext;
    }
}
