using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assigment1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            // 1. Kordhi ProgressBar-ka
            progressBar1.Increment(5);

            // 2. Hubi haddii uu buuxsamay
            if (progressBar1.Value >= 100)
            {
                timer1.Stop(); // Jooji timer-ka

                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }
    }
}




