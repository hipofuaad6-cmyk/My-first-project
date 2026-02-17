using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToeGame
{
    public partial class Form1 : Form
    {
        // Variables-ka ciyaarta maamulaya
        bool isXTurn = true;
        int turnCount = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // Tani waa meesha badhamada ay ku xiran yihiin (Event Handler)
        private void Button_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (b.Text == "")
            {
                if (isXTurn)
                {
                    b.Text = "X";
                    b.ForeColor = Color.Blue;
                    lblStatus.Text = "Player O's Turn";
                }
                else
                {
                    b.Text = "O";
                    b.ForeColor = Color.Red;
                    lblStatus.Text = "Player X's Turn";
                }

                isXTurn = !isXTurn;
                b.Enabled = false;
                turnCount++;
                CheckForWinner();
            }
        }

        // Function-ka hubinaya qofka guulaystay
        private void CheckForWinner()
        {
            bool winnerFound = false;

            // Hubi Rows, Columns iyo Diagonals
            if ((btn1.Text == btn2.Text && btn2.Text == btn3.Text && btn1.Text != "") ||
                (btn4.Text == btn5.Text && btn5.Text == btn6.Text && btn4.Text != "") ||
                (btn7.Text == btn8.Text && btn8.Text == btn9.Text && btn7.Text != "") ||
                (btn1.Text == btn4.Text && btn4.Text == btn7.Text && btn1.Text != "") ||
                (btn2.Text == btn5.Text && btn5.Text == btn8.Text && btn2.Text != "") ||
                (btn3.Text == btn6.Text && btn6.Text == btn9.Text && btn3.Text != "") ||
                (btn1.Text == btn5.Text && btn5.Text == btn9.Text && btn1.Text != "") ||
                (btn3.Text == btn5.Text && btn5.Text == btn7.Text && btn3.Text != ""))
            {
                winnerFound = true;
            }

            if (winnerFound)
            {
                string winner = !isXTurn ? "X" : "O";
                lblStatus.Text = winner + " ayaa guulaystay!";
                MessageBox.Show("Hambalyo! " + winner + " ayaa guulaystay!", "Ciyaartu way dhammaatay");
                ResetGame();
            }
            else if (turnCount == 9)
            {
                lblStatus.Text = "Barbardhac!";
                MessageBox.Show("Barbardhac!", "Game Over");
                ResetGame();
            }
        }

        // Marka la riixo badhanka Reset
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        // Function-ka dib u bilaabaya ciyaarta
        private void ResetGame()
        {
            isXTurn = true;
            turnCount = 0;
            lblStatus.Text = "Player X's Turn";

            // Loop nadiifinaya dhamaan badhamada 
            foreach (Control c in Controls)
            {
                if (c is Button && (c.Name.StartsWith("button")))
                {
                    c.Text = "";
                    c.Enabled = true;
                    c.BackColor = SystemColors.Control;
                }
            }
        }
    }
}
