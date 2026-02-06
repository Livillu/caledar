using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace caledar
{
    public partial class Finsertroom : Form
    {
        public class OrderMsg
        {
            public string Name { get; set; }
            public string Tel { get; set; }
            public string Room { get; set; }
        }
        public OrderMsg msg = new OrderMsg();
        public Finsertroom()
        {
            InitializeComponent();
        }

        public string D1 = "";
        public string D2 = "";
        public string D3 = "";
        private void Finsertroom_Load(object sender, EventArgs e)
        {
            if(D1 !="") textBox1.Text = D1;
            if (D2 != "") textBox2.Text = D2;
            if (D3 != "") textBox3.Text = D3;
        }
    }
}
