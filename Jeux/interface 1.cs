using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jeux
{
    public partial class interface_1 : Form
    {
        public interface_1()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        
    
            {
                // Naviguer vers Form2
                interface_2 interface_2 = new interface_2();
                interface_2.Show();
                this.Hide();
            }
    }
}
