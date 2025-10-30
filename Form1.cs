using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe.Properties;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int x = 0;
        public void CheckWinner() {
            x++;
            bool b = false;
            if (pictureBox1.Tag == pictureBox2.Tag && pictureBox1.Tag == pictureBox3.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox1.BackColor = Color.Lime;
                pictureBox2.BackColor = Color.Lime;
                pictureBox3.BackColor = Color.Lime;
            }
            else if (pictureBox1.Tag == pictureBox4.Tag && pictureBox1.Tag == pictureBox7.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox1.BackColor = Color.Lime;
                pictureBox4.BackColor = Color.Lime;
                pictureBox7.BackColor = Color.Lime;
            }
            else if (pictureBox2.Tag == pictureBox5.Tag && pictureBox2.Tag == pictureBox8.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox2.BackColor = Color.Lime;
                pictureBox5.BackColor = Color.Lime;
                pictureBox8.BackColor = Color.Lime;
            }
            else if (pictureBox3.Tag == pictureBox6.Tag && pictureBox3.Tag == pictureBox9.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox3.BackColor = Color.Lime;
                pictureBox6.BackColor = Color.Lime;
                pictureBox9.BackColor = Color.Lime;
            }
            else if (pictureBox4.Tag == pictureBox5.Tag && pictureBox4.Tag == pictureBox6.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox5.BackColor = Color.Lime;
                pictureBox4.BackColor = Color.Lime;
                pictureBox6.BackColor = Color.Lime;
            }
            else if (pictureBox7.Tag == pictureBox8.Tag && pictureBox7.Tag == pictureBox9.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox8.BackColor = Color.Lime;
                pictureBox9.BackColor = Color.Lime;
                pictureBox7.BackColor = Color.Lime;
            }
            else if (pictureBox1.Tag == pictureBox5.Tag && pictureBox1.Tag == pictureBox9.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox1.BackColor = Color.Lime;
                pictureBox5.BackColor = Color.Lime;
                pictureBox9.BackColor = Color.Lime;
            }
            else if (pictureBox3.Tag == pictureBox5.Tag && pictureBox3.Tag == pictureBox7.Tag)
            {
                label_Winner.Text = label_Player.Text;
                label_Player.Text = "Game Over";
                b = true;
                pictureBox3.BackColor = Color.Lime;
                pictureBox5.BackColor = Color.Lime;
                pictureBox7.BackColor = Color.Lime;
            }
            else if (x == 9)
            {
                label_Winner.Text = "Draw";
                label_Player.Text = "Game Over";
                b = true;
            }
            else {
                if (label_Player.Text == "Player 1")
                    label_Player.Text = "player 2";
                else
                    label_Player.Text = "Player 1";
            }
            if (b) { 
                pictureBox1.Enabled = false;
                pictureBox2.Enabled = false;
                pictureBox3.Enabled = false;
                pictureBox4.Enabled = false;
                pictureBox5.Enabled = false;
                pictureBox6.Enabled = false;
                pictureBox7.Enabled = false;
                pictureBox8.Enabled = false;
                pictureBox9.Enabled = false;
            }
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color clr=Color.White;
            Pen myPen = new Pen(clr);
            myPen.Width = 10;
            myPen.StartCap=System.Drawing.Drawing2D.LineCap.Round;
            myPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(myPen, 300, 150, 600, 150);
            e.Graphics.DrawLine(myPen, 300, 270, 600, 270);
            e.Graphics.DrawLine(myPen, 400, 50, 400, 370);
            e.Graphics.DrawLine(myPen, 510, 50, 510, 370);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox1.Image = Resources.X;
                pictureBox1.Tag = "1";
                CheckWinner();
            }
            else {
                pictureBox1.Image = Resources.O;
                pictureBox1.Tag = "2";
                CheckWinner();
            }
            pictureBox1.Enabled = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox2.Image = Resources.X;
                pictureBox2.Tag = "1";
                CheckWinner();
            }
            else
            {
                pictureBox2.Image = Resources.O;
                pictureBox2.Tag = "2";
                CheckWinner();
            }
            pictureBox2.Enabled = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox3.Image = Resources.X;
                pictureBox3.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox3.Image = Resources.O;
                pictureBox3.Tag = "2";
                
                CheckWinner();
            }
            pictureBox3.Enabled = false;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox4.Image = Resources.X;
                pictureBox4.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox4.Image = Resources.O;
                pictureBox4.Tag = "2";
               
                CheckWinner();
            }
            pictureBox4.Enabled = false;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox5.Image = Resources.X;
                pictureBox5.Tag = "1";
               
                CheckWinner();
            }
            else
            {
                pictureBox5.Image = Resources.O;
                pictureBox5.Tag = "2";
                
                CheckWinner();
            }
            pictureBox5.Enabled = false;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox6.Image = Resources.X;
                pictureBox6.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox6.Image = Resources.O;
                pictureBox6.Tag = "2";
               
                CheckWinner();
            }
            pictureBox6.Enabled = false;
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox7.Image = Resources.X;
                pictureBox7.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox7.Image = Resources.O;
                pictureBox7.Tag = "2";
                
                CheckWinner();
            }
            pictureBox7.Enabled = false;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox8.Image = Resources.X;
                pictureBox8.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox8.Image = Resources.O;
                pictureBox8.Tag = "2";
                
                CheckWinner();
            }
            pictureBox8.Enabled = false;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (label_Player.Text == "Player 1")
            {
                pictureBox9.Image = Resources.X;
                pictureBox9.Tag = "1";
                
                CheckWinner();
            }
            else
            {
                pictureBox9.Image = Resources.O;
                pictureBox9.Tag = "2";
                
                CheckWinner();
            }
            pictureBox9.Enabled = false;
        }

        private void btn_RestartGame_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.Question;
            pictureBox2.Image = Resources.Question;
            pictureBox3.Image = Resources.Question;
            pictureBox4.Image = Resources.Question;
            pictureBox5.Image = Resources.Question;
            pictureBox6.Image = Resources.Question;
            pictureBox7.Image = Resources.Question;
            pictureBox8.Image = Resources.Question;
            pictureBox9.Image = Resources.Question;

            pictureBox1.Enabled = true;
            pictureBox2.Enabled = true;
            pictureBox3.Enabled = true;
            pictureBox4.Enabled = true;
            pictureBox5.Enabled = true;
            pictureBox6.Enabled = true;
            pictureBox7.Enabled = true;
            pictureBox8.Enabled = true;
            pictureBox9.Enabled = true;

            label_Winner.Text = "In Progress";
            label_Player.Text = "Player 1";

            pictureBox1.BackColor = Color.Black;
            pictureBox2.BackColor = Color.Black;
            pictureBox3.BackColor = Color.Black;
            pictureBox4.BackColor = Color.Black;
            pictureBox5.BackColor = Color.Black;
            pictureBox6.BackColor = Color.Black;
            pictureBox7.BackColor = Color.Black;
            pictureBox8.BackColor = Color.Black;
            pictureBox9.BackColor = Color.Black;

            pictureBox1.Tag = 10;
            pictureBox2.Tag = 20;
            pictureBox3.Tag = 3;
            pictureBox4.Tag = 4;
            pictureBox5.Tag = 5;
            pictureBox6.Tag = 6;
            pictureBox7.Tag = 7;
            pictureBox8.Tag = 8;
            pictureBox9.Tag = 9;
            x = 0;
        }
    }
}
