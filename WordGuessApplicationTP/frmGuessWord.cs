using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordGuessApplicationTP
{
    public partial class frmGuessWord : Form
    {
        string wordToGuess = "computer";
        public frmGuessWord()
        {
            InitializeComponent();
            lblWord.Text = "c??????r";
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string guess = txtGuess.Text.ToLower();

            if (guess == wordToGuess)
            {
                lblWord.Text = wordToGuess;
                MessageBox.Show("Correct guess!");
            }
            else
            {
                lstWrong.Items.Add(guess);
                MessageBox.Show("Wrong guess! Try again.");
            }

            txtGuess.Clear();
        }
    }
}
