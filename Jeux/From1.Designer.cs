// Form1.Designer.cs
namespace Jeux
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.textBoxPlayer1 = new System.Windows.Forms.TextBox();
            this.textBoxPlayer2 = new System.Windows.Forms.TextBox();
            this.labelPlayer1Score = new System.Windows.Forms.Label();
            this.labelPlayer2Score = new System.Windows.Forms.Label();
            this.pictureBoxDice1 = new System.Windows.Forms.PictureBox();
            this.pictureBoxDice2 = new System.Windows.Forms.PictureBox();
            this.buttonRollDicePlayer1 = new System.Windows.Forms.Button();
            this.buttonRollDicePlayer2 = new System.Windows.Forms.Button();
            this.buttonRestartGame = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDice1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDice2)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxPlayer1
            // 
            this.textBoxPlayer1.Font = new System.Drawing.Font("Felix Titling", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPlayer1.Location = new System.Drawing.Point(30, 89);
            this.textBoxPlayer1.Name = "textBoxPlayer1";
            this.textBoxPlayer1.Size = new System.Drawing.Size(175, 26);
            this.textBoxPlayer1.TabIndex = 0;
            this.textBoxPlayer1.Text = "Joueur 1";
            this.textBoxPlayer1.TextChanged += new System.EventHandler(this.textBoxPlayer1_TextChanged);
            // 
            // textBoxPlayer2
            // 
            this.textBoxPlayer2.Font = new System.Drawing.Font("Felix Titling", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPlayer2.Location = new System.Drawing.Point(515, 89);
            this.textBoxPlayer2.Name = "textBoxPlayer2";
            this.textBoxPlayer2.Size = new System.Drawing.Size(220, 26);
            this.textBoxPlayer2.TabIndex = 1;
            this.textBoxPlayer2.Text = "Joueur 2";
            this.textBoxPlayer2.TextChanged += new System.EventHandler(this.textBoxPlayer2_TextChanged);
            // 
            // labelPlayer1Score
            // 
            this.labelPlayer1Score.Font = new System.Drawing.Font("Felix Titling", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer1Score.Location = new System.Drawing.Point(26, 48);
            this.labelPlayer1Score.Name = "labelPlayer1Score";
            this.labelPlayer1Score.Size = new System.Drawing.Size(235, 20);
            this.labelPlayer1Score.TabIndex = 2;
            this.labelPlayer1Score.Text = "Score Joueur 1: 0";
            this.labelPlayer1Score.Click += new System.EventHandler(this.labelPlayer1Score_Click);
            // 
            // labelPlayer2Score
            // 
            this.labelPlayer2Score.Font = new System.Drawing.Font("Felix Titling", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer2Score.Location = new System.Drawing.Point(511, 48);
            this.labelPlayer2Score.Name = "labelPlayer2Score";
            this.labelPlayer2Score.Size = new System.Drawing.Size(224, 20);
            this.labelPlayer2Score.TabIndex = 3;
            this.labelPlayer2Score.Text = "Score Joueur 2: 0";
            this.labelPlayer2Score.Click += new System.EventHandler(this.labelPlayer2Score_Click);
            // 
            // pictureBoxDice1
            // 
            this.pictureBoxDice1.Location = new System.Drawing.Point(30, 148);
            this.pictureBoxDice1.Name = "pictureBoxDice1";
            this.pictureBoxDice1.Size = new System.Drawing.Size(175, 133);
            this.pictureBoxDice1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxDice1.TabIndex = 4;
            this.pictureBoxDice1.TabStop = false;
            this.pictureBoxDice1.Click += new System.EventHandler(this.pictureBoxDice1_Click);
            // 
            // pictureBoxDice2
            // 
            this.pictureBoxDice2.Location = new System.Drawing.Point(511, 148);
            this.pictureBoxDice2.Name = "pictureBoxDice2";
            this.pictureBoxDice2.Size = new System.Drawing.Size(224, 133);
            this.pictureBoxDice2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxDice2.TabIndex = 5;
            this.pictureBoxDice2.TabStop = false;
            this.pictureBoxDice2.Click += new System.EventHandler(this.pictureBoxDice2_Click);
            // 
            // buttonRollDicePlayer1
            // 
            this.buttonRollDicePlayer1.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRollDicePlayer1.Location = new System.Drawing.Point(30, 324);
            this.buttonRollDicePlayer1.Name = "buttonRollDicePlayer1";
            this.buttonRollDicePlayer1.Size = new System.Drawing.Size(150, 50);
            this.buttonRollDicePlayer1.TabIndex = 6;
            this.buttonRollDicePlayer1.Text = "Lancer Dés Joueur 1";
            this.buttonRollDicePlayer1.UseVisualStyleBackColor = true;
            this.buttonRollDicePlayer1.Click += new System.EventHandler(this.buttonRollDicePlayer1_Click);
            // 
            // buttonRollDicePlayer2
            // 
            this.buttonRollDicePlayer2.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRollDicePlayer2.Location = new System.Drawing.Point(564, 324);
            this.buttonRollDicePlayer2.Name = "buttonRollDicePlayer2";
            this.buttonRollDicePlayer2.Size = new System.Drawing.Size(150, 50);
            this.buttonRollDicePlayer2.TabIndex = 7;
            this.buttonRollDicePlayer2.Text = "Lancer Dés Joueur 2";
            this.buttonRollDicePlayer2.UseVisualStyleBackColor = true;
            this.buttonRollDicePlayer2.Click += new System.EventHandler(this.buttonRollDicePlayer2_Click);
            // 
            // buttonRestartGame
            // 
            this.buttonRestartGame.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRestartGame.Location = new System.Drawing.Point(313, 381);
            this.buttonRestartGame.Name = "buttonRestartGame";
            this.buttonRestartGame.Size = new System.Drawing.Size(150, 50);
            this.buttonRestartGame.TabIndex = 8;
            this.buttonRestartGame.Text = "Redémarrer Jeu";
            this.buttonRestartGame.UseVisualStyleBackColor = true;
            this.buttonRestartGame.Click += new System.EventHandler(this.buttonRestartGame_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(769, 467);
            this.Controls.Add(this.buttonRestartGame);
            this.Controls.Add(this.buttonRollDicePlayer2);
            this.Controls.Add(this.buttonRollDicePlayer1);
            this.Controls.Add(this.pictureBoxDice2);
            this.Controls.Add(this.pictureBoxDice1);
            this.Controls.Add(this.labelPlayer2Score);
            this.Controls.Add(this.labelPlayer1Score);
            this.Controls.Add(this.textBoxPlayer2);
            this.Controls.Add(this.textBoxPlayer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "spidy";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDice1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDice2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPlayer1;
        private System.Windows.Forms.TextBox textBoxPlayer2;
        private System.Windows.Forms.Label labelPlayer1Score;
        private System.Windows.Forms.Label labelPlayer2Score;
        private System.Windows.Forms.PictureBox pictureBoxDice1;
        private System.Windows.Forms.PictureBox pictureBoxDice2;
        private System.Windows.Forms.Button buttonRollDicePlayer1;
        private System.Windows.Forms.Button buttonRollDicePlayer2;
        private System.Windows.Forms.Button buttonRestartGame;
    }
}
