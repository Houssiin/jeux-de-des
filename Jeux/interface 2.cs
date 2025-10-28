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
    public partial class interface_2 : Form
    {
        public interface_2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Naviguer vers Form2
            Form2 Form2 = new Form2();
           Form2.Show();
            this.Hide();
        }
    }
}
