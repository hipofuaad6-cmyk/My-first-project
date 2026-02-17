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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {


            if (txtUser.Text == "admin" && txtPass.Text == "1234")
            {
                MessageBox.Show("Guul! Waa lagu soo dhaweeyay.");

            }
            else
            {
                MessageBox.Show("Username-ka ama Password-ku waa khalad!");
                // Application.Exit(); 
                //Envirnoment.Exit(0);

                //to close a form only   this.close();

               
            
            }
        }

    }
}


