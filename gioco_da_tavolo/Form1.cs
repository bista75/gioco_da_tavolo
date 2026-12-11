using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_da_tavolo
{
    public partial class Form1 : Form
    {

        
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
           
            int passo = 70;
            int x = p2.Location.X;
            int y = p2.Location.Y;
            int limiteDestro = this.ClientSize.Width - p2.Width;
            Random dado = new Random();
            int numero = dado.Next(1, 7);
            lbl_n1.Text = "Numero uscito: " + numero.ToString();
           
            string nomeImmagine = "";

            switch (numero)
            {
                case 1:
                    p.Image = Properties.Resources.dice1;
                    
                    
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    p2.Location = new Point(x, y);
                    break;
                case 2:
                    p.Image = Properties.Resources.dice2;
                    passo = 70 * 2;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    p2.Location = new Point(x, y);
                    break;
                case 3:
                    p.Image = Properties.Resources.dice3;
                    passo = 70 * 3;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    p2.Location = new Point(x, y);
                    break;
                case 4:
                    p.Image = Properties.Resources.dice4;
                    passo = 70 * 4;
                    break;
                case 5:
                    p.Image = Properties.Resources.dice5;
                    passo = 70 * 5;
                    break;
                case 6:
                    p.Image = Properties.Resources.dice6;
                    passo = 70 * 6;
                    break;
            }

           
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
