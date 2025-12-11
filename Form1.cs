using System;
using System.Drawing;
using System.Windows.Forms;

namespace RepeatedNumberGame
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        private byte timePassed = 0;
        private byte currentRound = 1;
        private Label[,] lblGrid;
        private int[,] matrixGrid;

        private struct stGameInfo
        {
            public byte rounds;
            public byte correctAns;
            public byte wrongAns;
        }

        stGameInfo gameInfo = new stGameInfo();

        public Form1()
        {
            InitializeComponent();
        }

        private void CreateGrid()
        {
            tblNumbers.Controls.Clear();

            byte rows = 5;
            byte cols = 5;

            lblGrid = new Label[rows, cols];

            for (byte r = 0; r < rows; r++)
            {
                for (byte c = 0; c < cols; c++)
                {
                    Label lbl = new Label();
                    lbl.Text = "";
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                    lbl.BackColor = Color.CornflowerBlue;
                    lbl.ForeColor = Color.White;
                    lbl.Margin = new Padding(4);

                    tblNumbers.Controls.Add(lbl, r, c);
                    lblGrid[r, c] = lbl;
                }
            }
        }

        private int[,] GenerateMatrixNumbers()
        {
            byte rows = 5;
            byte cols = 5;

            int[,] matrix = new int[rows, cols];

            for(byte i = 0; i< rows; i++)
            {
                for (byte j = 0; j < cols; j++)
                {
                    matrix[i, j] = rand.Next(1, 10);
                }
            }
            return matrix;
        }

        private void FillTable()
        {
            matrixGrid = GenerateMatrixNumbers();

            for (byte r = 0; r < matrixGrid.GetLength(0); r++)
            {
                for (byte c = 0; c < matrixGrid.GetLength(1); c++)
                {
                    lblGrid[r, c].Text = matrixGrid[r, c].ToString();
                }
            }
        }

        private void SetTargetNumber()
        {
            lblTarget.Text = rand.Next(1, 10).ToString();
        }

        private byte CountTargetInGrid()
        {
            byte countNo = 0;
            int target = int.Parse(lblTarget.Text);

            for (byte r = 0; r < lblGrid.GetLength(0); r++)
            {
                for (byte c = 0; c < lblGrid.GetLength(1); c++)
                {
                    if (matrixGrid[r, c] == target) 
                    {
                        countNo++;
                    }
                }
            }
            return countNo;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateGrid();
        }

        private void Start()
        {
            currentRound = 1;
            gameInfo.correctAns = 0;
            gameInfo.wrongAns = 0;
            gameInfo.rounds = (byte)nudRounds.Value;

            lblRound.Visible = true;
            lblTarget.Visible = true;
            lblTimer.Visible = true;

            StartRound();
        }

        private void StartRound()
        {
            if(currentRound > nudRounds.Value)
            {
                EndGame();
                return;
            }

            timePassed = 10;

            FillTable();
            SetTargetNumber();

            lblRound.Text = $"Round: {currentRound}";
            lblTimer.Text = $"Timer: {timePassed}";

            txtAnswer.Clear();
            timer1.Start();
        }

        private void EndGame()
        {
            string status = (gameInfo.correctAns > gameInfo.wrongAns) ? "You Won!"
                : (gameInfo.correctAns < gameInfo.wrongAns) ? "You Lost"
                : "It's a Draw!";

            MessageBox.Show(
                status +
                "\nGame Finished!\n\n" +
                "Rounds: " + gameInfo.rounds + "\n" +
                "Correct Answers: " + gameInfo.correctAns + "\n" +
                "Wrong Answers: " + gameInfo.wrongAns,
                "Final Results",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Reset();
        }

        private void Check()
        {
            timer1.Stop();

            byte correct = CountTargetInGrid();
            byte user = 0;

            if(!byte.TryParse(txtAnswer.Text, out user))
            {
                MessageBox.Show("Enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                StartRound();
                return;
            }

            if (user == correct)
            {
                gameInfo.correctAns++;
                MessageBox.Show("Your Answer Is True!", "Good Job", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                gameInfo.wrongAns++;
                MessageBox.Show("Your Answer Is False!\nCorrect Answer: " + correct,
                    "Incorrect",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            currentRound++;
            StartRound();
        }

        private void Reset()
        {
            lblRound.Visible = false;
            lblTarget.Visible = false;
            lblTimer.Visible = false;
            txtAnswer.Clear();
            currentRound = 1;
            gameInfo.correctAns = 0;
            gameInfo.wrongAns = 0;


            if (lblGrid != null)
            {
                for (byte r = 0; r < lblGrid.GetLength(0); r++)
                {
                    for (byte c = 0; c < lblGrid.GetLength(1); c++)
                    {
                        lblGrid[r, c].Text = "";
                    }
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Start();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            Check();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            timePassed--;
            lblTimer.Text = $"Timer: {timePassed}";

            if (timePassed == 0) 
            {
                timer1.Stop();

                gameInfo.wrongAns++;

                byte correct = CountTargetInGrid();

                MessageBox.Show(
                    "Time is up!\nCorrect Answer: " + correct,
                    "Round Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                currentRound++;
                StartRound();
            }
        }
    }
}