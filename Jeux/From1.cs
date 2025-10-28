using System;
using System.Drawing;
using System.Windows.Forms;

namespace Jeux
{
    public partial class Form1 : Form
    {
        private Random rand;
        private int player1Score;
        private int player2Score;
        

        public Form1()
        {
            InitializeComponent();
            rand = new Random();
            ResetGame();
        }

        private void ResetGame()
        {
            player1Score = 0;
            player2Score = 0;
            labelPlayer1Score.Text = $"Score {textBoxPlayer1.Text}: 0";
            labelPlayer2Score.Text = $"Score {textBoxPlayer2.Text}: 0";
            buttonRollDicePlayer1.Text = $"Lancer Dés {textBoxPlayer1.Text}";
            buttonRollDicePlayer2.Text = $"Lancer Dés {textBoxPlayer2.Text}";
            buttonRollDicePlayer1.Enabled = true;
            buttonRollDicePlayer2.Enabled = true;
            buttonRestartGame.Enabled = false;
        }

        private void buttonRollDicePlayer1_Click(object sender, EventArgs e)
        {
            int dice1 = rand.Next(1, 7);
            int dice2 = rand.Next(1, 7);
            DisplayDice(dice1, dice2);
            ProcessRoll(dice1, dice2, 1);
            
        }

        private void buttonRollDicePlayer2_Click(object sender, EventArgs e)
        {
            int dice1 = rand.Next(1, 7);
            int dice2 = rand.Next(1, 7);
            DisplayDice(dice1, dice2);
            ProcessRoll(dice1, dice2, 2);
        
        }

        private void DisplayDice(int dice1, int dice2)
        {
            pictureBoxDice1.Image = Image.FromFile($"Dices/dice{dice1}.jpg");
            pictureBoxDice2.Image = Image.FromFile($"Dices/dice{dice2}.jpg");
        }

        private void ProcessRoll(int dice1, int dice2, int player)
        {
            int rollScore = dice1 + dice2;
            if (player == 1)
            {
                player1Score += rollScore;
            }
            else
            {
                player2Score += rollScore;
            }

            UpdateScores();

            if (dice1 == 6 && dice2 == 6)
            {
                DeclareWinner();
            }
        }

        private void UpdateScores()
        {
            labelPlayer1Score.Text = $"Score {textBoxPlayer1.Text}: {player1Score}";
            labelPlayer2Score.Text = $"Score {textBoxPlayer2.Text}: {player2Score}";
        }

        private void DeclareWinner()
        {
            buttonRollDicePlayer1.Enabled = false;
            buttonRollDicePlayer2.Enabled = false;
            buttonRestartGame.Enabled = true;

            string winner;
            if (player1Score > player2Score)
            {
                winner = textBoxPlayer1.Text;
            }
            else if (player2Score > player1Score)
            {
                winner = textBoxPlayer2.Text;
            }
            else
            {
                MessageBox.Show("Match nul !");
                return;
            }

            MessageBox.Show($"{winner} a gagné avec un score de {Math.Max(player1Score, player2Score)} !");
        }

        private void buttonRestartGame_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void textBoxPlayer1_TextChanged(object sender, EventArgs e)
        {
            String sc=textBoxPlayer1.Text;
            buttonRollDicePlayer1.Text = $"Lancer Dés {sc}";
            
        }

        private void textBoxPlayer2_TextChanged(object sender, EventArgs e)
        {
            
            buttonRollDicePlayer2.Text = $"Lancer Dés {textBoxPlayer2.Text}";
        }

        private void labelPlayer1Score_Click(object sender, EventArgs e)
        {

        }

        private void labelPlayer2Score_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxDice2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxDice1_Click(object sender, EventArgs e)
        {

        }
    }
}
