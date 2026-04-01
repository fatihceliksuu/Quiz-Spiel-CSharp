using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizSpiel___C_
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        int time = 20;

        string[] questions = {
    "Hauptstadt von Frankreich?",
    "Größtes Tier der Welt?",
    "Welcher Planet ist der vierte von der Sonne?",
    "Wer entwickelte die Relativitätstheorie?",
    "Wie viele Kontinente gibt es auf der Erde?",
    "Was ist die Hauptstadt von Deutschland?",
    "Welches Element hat das chemische Symbol O?",
    "Wie heißt der längste Fluss der Welt?"
};

        string[] answers = {
    "Paris",
    "Blauwal",
    "Mars",
    "Einstein",
    "7",
    "Berlin",
    "Sauerstoff",
    "Nil"
};

        int currentQuestion = 0;
        int score = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();

            for (int i = questions.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);


                var tempQ = questions[i];
                questions[i] = questions[j];
                questions[j] = tempQ;


                var tempA = answers[i];
                answers[i] = answers[j];
                answers[j] = tempA;
            }

            lblQuestion.Text = questions[currentQuestion];
            lblScore.Text = "Zeit: 20";
            quizTimer.Start();
        }

        private void quizTimer_Tick(object sender, EventArgs e)
        {
            time--;
            lblScore.Text = "Zeit: " + time + " | Punkte: " + score;

            if (time == 0)
            {
                quizTimer.Stop();
                MessageBox.Show("Zeit ist abgelaufen!");

                currentQuestion++;

                if (currentQuestion < questions.Length)
                {
                    lblQuestion.Text = questions[currentQuestion];
                    txtAnswer.Text = "";
                    time = 20;
                    quizTimer.Start();
                }
                else
                {
                    quizTimer.Stop();

                    var result = MessageBox.Show(
                        "Quiz beendet! Punkte: " + score + "\nMöchtest du noch einmal spielen?",
                        "Ende",
                        MessageBoxButtons.YesNo
                    );

                    if (result == DialogResult.Yes)
                    {
                        currentQuestion = 0;
                        score = 0;
                        time = 20;

                        lblQuestion.Text = questions[currentQuestion];
                        txtAnswer.Text = "";
                        lblScore.Text = "Zeit: 20 | Punkte: 0";

                        quizTimer.Start();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
            }
        }

        private void btnAnswer_Click(object sender, EventArgs e)
        {
            if (currentQuestion >= questions.Length)
                return;
            quizTimer.Stop();
            string userAnswer = txtAnswer.Text;


            if (userAnswer.Trim().ToLower() == answers[currentQuestion].ToLower())
            {
                MessageBox.Show("Richtig!");
                score++;
            }
            else
            {
                MessageBox.Show("Falsch!");
            }


            currentQuestion++;


            if (currentQuestion < questions.Length)
            {
                lblQuestion.Text = questions[currentQuestion];
                txtAnswer.Text = "";
                time = 20;
                quizTimer.Start();
            }
            else
            {
                quizTimer.Stop();

                var result = MessageBox.Show(
                    "Quiz beendet! Punkte: " + score + "\nMöchtest du noch einmal spielen?",
                    "Ende",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    currentQuestion = 0;
                    score = 0;
                    time = 20;

                    lblQuestion.Text = questions[currentQuestion];
                    txtAnswer.Text = "";
                    lblScore.Text = "Zeit: 20 | Punkte: 0";

                    quizTimer.Start();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAnswer.PerformClick();
            }
        }
    }
}
