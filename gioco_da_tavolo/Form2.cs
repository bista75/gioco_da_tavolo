using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_da_tavolo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            Form1 gioco = new Form1();
            gioco.FormClosed += (s, args) => this.Close();
            gioco.Show();
            this.Hide();
           
        }
    }
}
