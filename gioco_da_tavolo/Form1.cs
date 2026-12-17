using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_da_tavolo
{
    public partial class Form1 : Form
    {

        int turno = 1;
        int dir1 = 1;
        int dir2 = 1;
        public Form1()
        {
            InitializeComponent();
            
            p2.Location = new Point(-5, 448); 
            p5.Location = new Point(40, 462);
           
        }


        private void btn_n1_Click(object sender, EventArgs e)
        {
            
            int passo = 87;
            PictureBox pedina = (turno == 1) ? p2 : p5;
            int x = pedina.Location.X;
            int y = pedina.Location.Y;
            int limiteDestro = this.ClientSize.Width - pedina.Width;
            Random dado = new Random();
            int numero = dado.Next(1, 7);
            lbl_n1.Text = "Numero uscito: " + numero.ToString();
          

            string nomeImmagine = "";

            switch (numero)
            {
                case 1:
                    p3.Image = Properties.Resources.dice1;
                    
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
                case 2:
                    p3.Image = Properties.Resources.dice2;
                    passo = 87 * 2;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
                case 3:
                    p3.Image = Properties.Resources.dice3;
                    passo = 87 * 3;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
                case 4:
                    p3.Image = Properties.Resources.dice4;
                    passo = 87 * 4;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
                case 5:
                    p3.Image = Properties.Resources.dice5;
                    passo = 87 * 5;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
                case 6:
                    p3.Image = Properties.Resources.dice6;
                    passo = 87 * 6;
                    if (x + passo <= limiteDestro)
                        x += passo;
                    else
                        x = limiteDestro; // Si ferma al bordo destro

                    pedina.Location = new Point(x, y);
                    break;
            }
            
            int direzione;
            if (turno == 1)
            {
                turno = 2;
            }
            else
            {
                turno = 1;
            }
            lbl_n2.Text = "TURNO: player " + turno;


        }

       
    }
}
