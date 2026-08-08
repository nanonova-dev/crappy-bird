namespace flappy_bird_game
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8;
        int gravity = 5;
        int score = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pipetop_Click(object sender, EventArgs e)
        {

        }

        private void ground_Click(object sender, EventArgs e)
        {

        }

        private void gametimerEvent(object sender, EventArgs e)
        {
            crappy.Top += gravity;
            pipebottom.Left -= pipeSpeed;
            pipetop.Left -= pipeSpeed;
            Scorebox.Text = "Score: " + score;

            if (pipebottom.Left < -130)
            {
                pipebottom.Left = 700;
                score++;
            }
            if (pipetop.Left < -90)
            {
                pipetop.Left = 650;
                score++;
            }
            if (crappy.Bounds.IntersectsWith(pipetop.Bounds)) 
            {
                Endgame();

            }
            if (crappy.Bounds.IntersectsWith(pipebottom.Bounds))
            {
                Endgame();

            }

            if (crappy.Bounds.IntersectsWith(ground.Bounds))

            {
                Endgame();
            }
            if (crappy.Top < -25)
            {
                Endgame();
            }

        }

        private void gameKeyup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 5;
            }

        }

        private void gameKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -10;
            }
        }
        private void Endgame()
        {
            gameTimer.Stop();
            gameovertext.Text += " GAME OVER";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
